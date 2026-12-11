namespace FinalLayout.Models;

public class SegmentItem
{
    public string Text { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public required string Value { get; set; }
    public object? Icon { get; set; }
}
