using Telerik.SvgIcons;

namespace FinalLayout.Navigation;

public sealed record NavAction(string Text, string Route, ISvgIcon Icon);
