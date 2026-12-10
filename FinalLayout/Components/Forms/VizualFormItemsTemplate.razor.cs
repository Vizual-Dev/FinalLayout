using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

namespace FinalLayout.Components.Forms;

public partial class VizualFormItemsTemplate
{
    private List<List<IFormItemBase>> _columnStacks = [];

    [EditorRequired, Parameter]
    public FormItemsTemplateContext FormContext { get; set; } = default!;

    [Parameter]
    public int FormColumns { get; set; } = 1;

    [Parameter]
    public IReadOnlyDictionary<string, int>? GroupColumns { get; set; }

    private bool UseColumnStacks => GroupColumns is { Count: > 0 } && FormColumns > 1;

    private IReadOnlyList<IReadOnlyList<IFormItemBase>> ColumnStacks => _columnStacks;

    protected override void OnParametersSet()
    {
        _columnStacks = [];

        if (GroupColumns is not { Count: > 0 })
        {
            return;
        }

        ValidateGroupColumns(GroupColumns, FormColumns);

        var items = FormContext?.Items;
        if (items is null)
        {
            return;
        }

        if (FormColumns > 1)
        {
            _columnStacks = new List<List<IFormItemBase>>(FormColumns);
            for (var i = 0; i < FormColumns; i++)
            {
                _columnStacks.Add([]);
            }
        }

        foreach (IFormItemBase item in items)
        {
            var targetColumn = ResolveColumn(item, GroupColumns);

            if (FormColumns > 1)
            {
                _columnStacks[targetColumn - 1].Add(item);
            }
        }
    }

    private static void ValidateGroupColumns(
        IReadOnlyDictionary<string, int> groupColumns,
        int formColumns
    )
    {
        foreach (var (token, column) in groupColumns)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Any(char.IsWhiteSpace))
            {
                throw new InvalidOperationException(
                    $"Invalid CSS class token '{token}' in {nameof(GroupColumns)}. Tokens must be non-empty single CSS class names."
                );
            }

            if (column <= 0)
            {
                throw new InvalidOperationException(
                    $"Column number for '{token}' must be greater than 0, but was {column}."
                );
            }

            if (formColumns > 1 && column > formColumns)
            {
                throw new InvalidOperationException(
                    $"Column number {column} for '{token}' exceeds {nameof(FormColumns)} ({formColumns})."
                );
            }
        }
    }

    private static int ResolveColumn(
        IFormItemBase item,
        IReadOnlyDictionary<string, int> groupColumns
    )
    {
        if (item is not IFormGroup group || string.IsNullOrWhiteSpace(group.Class))
        {
            return 1;
        }

        var tokens = group.Class.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        string? matchedToken = null;
        var matchedColumn = 1;
        List<string>? duplicateMatches = null;

        foreach (var token in tokens)
        {
            if (!groupColumns.TryGetValue(token, out var column))
            {
                continue;
            }

            if (matchedToken is null)
            {
                matchedToken = token;
                matchedColumn = column;
            }
            else if (!string.Equals(matchedToken, token, StringComparison.Ordinal))
            {
                duplicateMatches ??= [matchedToken];
                if (!duplicateMatches.Contains(token, StringComparer.Ordinal))
                {
                    duplicateMatches.Add(token);
                }
            }
        }

        if (duplicateMatches is not null)
        {
            throw new InvalidOperationException(
                $"Form group '{group.LabelText}' matches multiple configured column tokens: {string.Join(", ", duplicateMatches)}."
            );
        }

        return matchedColumn;
    }
}
