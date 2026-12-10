using Telerik.Blazor;

namespace FinalLayout.State;

public class ResponsiveState : ObservableState
{
    public bool IsSmallUp
    {
        get;
        set => SetValue(ref field, value);
    }

    public bool IsMediumUp
    {
        get;
        set => SetValue(ref field, value);
    }

    public bool IsLargeUp
    {
        get;
        set => SetValue(ref field, value);
    }

    public bool IsExtraLargeUp
    {
        get;
        set => SetValue(ref field, value);
    }

    public bool IsExtraExtraLargeUp
    {
        get;
        set => SetValue(ref field, value);
    }

    public bool IsExtraSmall => !IsSmallUp;

    public bool IsSmall => IsSmallUp && !IsMediumUp;

    public bool IsMedium => IsMediumUp && !IsLargeUp;

    public bool IsLarge => IsLargeUp && !IsExtraLargeUp;

    public bool IsExtraLarge => IsExtraLargeUp && !IsExtraExtraLargeUp;

    public bool IsExtraExtraLarge => IsExtraExtraLargeUp;

    public string FormSize =>
        IsLargeUp ? ThemeConstants.Form.Size.Small : ThemeConstants.Form.Size.Medium;

    public WizardStepperPosition StepperPosition =>
        IsLargeUp ? WizardStepperPosition.Left : WizardStepperPosition.Top;
}
