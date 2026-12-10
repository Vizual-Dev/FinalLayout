using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Telerik.Blazor.Components;

namespace FinalLayout;

public sealed class TelerikGridDataManager<T>(Func<T>? factory = null)
    where T : class, IHasClientSideId
{
    // Enter and Exit Grid Edit Mode Programmatically -  https://www.telerik.com/blazor-ui/documentation/knowledge-base/grid-add-edit-state
    // Popup Form Template - https://www.telerik.com/blazor-ui/documentation/components/grid/templates/popup-form-template

    public TelerikForm? FormRef { get; set; }
    public TelerikGrid<T>? GridRef { get; set; }
    public T? GridEditItem { get; set; }
    private bool InsertMode { get; set; }
    public bool IsNewItem => GridEditItem?.ClientSideId == Guid.Empty;

    public async Task OnValidFormSubmitHandlerAsync()
    {
        if (GridEditItem is null)
        {
            return;
        }

        if (IsNewItem)
        {
            CreateItem(GridEditItem);
        }
        else
        {
            UpdateItem(GridEditItem);
        }

        await CancelEditAsync();
    }

    public async Task AddItemAsync(T item, bool insertMode = false)
    {
        EnsureGridReference();

        InsertMode = insertMode;

        if (item.ClientSideId != Guid.Empty)
        {
            throw new InvalidOperationException("ClientSideId must be empty.");
        }

        var gridState = GridRef.GetState();
        gridState.InsertedItem = item;
        gridState.OriginalEditItem = null!;
        gridState.EditItem = null!;

        await GridRef.SetStateAsync(gridState);
    }

    public async Task AddItemAsync(bool insertMode = false)
    {
        EnsureGridReference();

        InsertMode = insertMode;

        var gridState = GridRef.GetState();
        gridState.InsertedItem = factory is null ? Activator.CreateInstance<T>() : factory.Invoke();
        gridState.OriginalEditItem = null!;
        gridState.EditItem = null!;

        await GridRef.SetStateAsync(gridState);
    }

    public async Task EditItemAsync(T item)
    {
        EnsureGridReference();

        var gridState = GridRef.GetState();

        gridState.InsertedItem = null!;
        gridState.OriginalEditItem = item;
        gridState.EditItem = JsonSerializer.Deserialize<T>(
            JsonSerializer.Serialize(item, Serialization.Default),
            Serialization.Default
        )!;

        await GridRef.SetStateAsync(gridState);
    }

    public async Task CancelEditAsync()
    {
        EnsureGridReference();

        var gridState = GridRef.GetState();

        gridState.InsertedItem = null!;
        gridState.OriginalEditItem = null!;
        gridState.EditItem = null!;

        await GridRef.SetStateAsync(gridState);

        GridEditItem = null;
    }

    public void CreateItem(T item)
    {
        EnsureGridReference();

        item.ClientSideId = Guid.NewGuid();

        var updatedData = GridRef.Data.ToList();

        if (InsertMode)
        {
            updatedData.Insert(0, item);
        }
        else
        {
            updatedData.Add(item);
        }

        OnDataChanged(new GridDataChangedEventArgs<T>(updatedData));
    }

    private void UpdateItem(T item)
    {
        EnsureGridReference();

        var updatedData = GridRef.Data.ToList();

        var index = updatedData.FindIndex(match => match.ClientSideId == item.ClientSideId);
        if (index != -1)
        {
            updatedData[index] = item;
        }

        OnDataChanged(new GridDataChangedEventArgs<T>(updatedData));
    }

    public void DeleteItem(T item)
    {
        EnsureGridReference();

        var updatedData = GridRef.Data.ToList();
        updatedData.RemoveAll(x => x.ClientSideId == item.ClientSideId);

        OnDataChanged(new GridDataChangedEventArgs<T>(updatedData));
    }

    [MemberNotNull(nameof(GridRef))]
    private bool EnsureGridReference()
    {
        return GridRef is null
            ? throw new InvalidOperationException("Grid reference is not set.")
            : true;
    }

    public event EventHandler<GridDataChangedEventArgs<T>>? DataChanged;

    private void OnDataChanged(GridDataChangedEventArgs<T> e)
    {
        var handler = DataChanged;
        handler?.Invoke(this, e);
    }
}

public class GridDataChangedEventArgs<T>(List<T> data) : EventArgs
    where T : class, IHasClientSideId
{
    public List<T> Data { get; } = data;
}

public interface IHasClientSideId
{
    Guid ClientSideId { get; set; }
}

public static class Serialization
{
    public static readonly JsonSerializerOptions Default = new JsonSerializerOptions();
}
