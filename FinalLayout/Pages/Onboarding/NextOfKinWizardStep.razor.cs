using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Pages.Onboarding;

public partial class NextOfKinWizardStep
{
    [EditorRequired, Parameter]
    public OnboardPersonCommand Input { get; set; }

    [CascadingParameter]
    public ResponsiveState ResponsiveState { get; set; } = default!;

    private bool IsLargeScreen => ResponsiveState.IsSmallUp;
    private int Columns => IsLargeScreen ? 2 : 1;
    private int ContactDetailsColumns => IsLargeScreen ? 3 : 1;
    private string FormSize => ResponsiveState.FormSize;
    private string ContactDetailsClass => IsLargeScreen ? "k-mt-4 k-col-span-2" : "";

    private readonly TelerikGridDataManager<NextOfKinDto> _dataManager = new(CreateNextOfKinDto);

    private static NextOfKinDto CreateNextOfKinDto()
    {
        return new NextOfKinDto
        {
            RelationshipId = 1,
            FirstName = "",
            Surname = "",
            Email = "",
        };
    }

    protected override void OnInitialized()
    {
        _dataManager.DataChanged += OnDataChangedAsync;
    }

    private async void OnDataChangedAsync(
        object? sender,
        GridDataChangedEventArgs<NextOfKinDto> args
    )
    {
        try
        {
            Input.NextOfKin = [.. args.Data];
        }
        catch (Exception exception)
        {
            await DispatchExceptionAsync(exception);
        }
    }
}
