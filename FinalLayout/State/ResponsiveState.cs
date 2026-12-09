namespace FinalLayout.State;

internal class ResponsiveState : ObservableState
{
    private bool _isSmallUp;
    private bool _isMediumUp;
    private bool _isLargeUp;
    private bool _isExtraLargeUp;
    private bool _isExtraExtraLargeUp;

    public bool IsSmallUp => _isSmallUp;

    public bool IsMediumUp => _isMediumUp;
    public bool IsLargeUp => _isLargeUp;

    public bool IsExtraLargeUp => _isExtraLargeUp;

    public bool IsExtraExtraLargeUp => _isExtraExtraLargeUp;

    public bool IsExtraSmall => !IsSmallUp;

    public bool IsSmall => IsSmallUp && !IsMediumUp;

    public bool IsMedium => IsMediumUp && !IsLargeUp;

    public bool IsLarge => IsLargeUp && !IsExtraLargeUp;

    public bool IsExtraLarge => IsExtraLargeUp && !IsExtraExtraLargeUp;

    public bool IsExtraExtraLarge => IsExtraExtraLargeUp;

    public Task SetSmallAsync(bool matches) => SetValueAsync(ref _isSmallUp, matches);

    public Task SetMediumAsync(bool matches) => SetValueAsync(ref _isMediumUp, matches);

    public Task SetLargeAsync(bool matches) => SetValueAsync(ref _isLargeUp, matches);

    public Task SetExtraLargeAsync(bool matches) => SetValueAsync(ref _isExtraLargeUp, matches);

    public Task SetExtraExtraLargeAsync(bool matches) =>
        SetValueAsync(ref _isExtraExtraLargeUp, matches);
}
