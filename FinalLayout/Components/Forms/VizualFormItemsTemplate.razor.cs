using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

namespace FinalLayout.Components.Forms;

public partial class VizualFormItemsTemplate
{
    private List<List<IFormItemBase>> _columnStacks = [];
    private IReadOnlyList<IFormItemBase> _visibleItems = [];

    [EditorRequired, Parameter]
    public FormItemsTemplateContext FormContext { get; set; } = default!;

    [Parameter]
    public int FormColumns { get; set; } = 1;

    /// <summary>
    /// Maximum width of each top-level column in pixels.
    /// Null leaves the layout unrestricted.
    /// </summary>
    [Parameter]
    public int? MaxColumnWidth { get; set; }

    [Parameter]
    public IReadOnlyDictionary<string, int>? GroupColumns { get; set; }

    [Parameter]
    public IReadOnlySet<string>? HiddenGroups { get; set; }

    [Parameter]
    public IReadOnlySet<string>? HiddenFields { get; set; }

    private bool UseColumnStacks => GroupColumns is { Count: > 0 } && FormColumns > 1;

    private IReadOnlyList<IReadOnlyList<IFormItemBase>> ColumnStacks => _columnStacks;

    private IReadOnlyList<IFormItemBase> VisibleItems => _visibleItems;

    private string ColumnsClass => MaxColumnWidth.HasValue
        ? "vizual-form-columns vizual-form-width-limit"
        : "vizual-form-columns";

    private string? ColumnWidthStyle => MaxColumnWidth is int width
        ? FormattableString.Invariant(
            $"--vizual-form-column-count: {FormColumns}; --vizual-form-column-max-width: {width}px;"
        )
        : null;

    protected override void OnParametersSet()
    {
        _columnStacks = [];
        _visibleItems = [];

        if (MaxColumnWidth.HasValue)
        {
            if (MaxColumnWidth.Value <= 0)
            {
                throw new InvalidOperationException(
                    $"{nameof(MaxColumnWidth)} must be greater than 0, but was {MaxColumnWidth.Value}."
                );
            }

            if (FormColumns <= 0)
            {
                throw new InvalidOperationException(
                    $"{nameof(FormColumns)} must be greater than 0 when {nameof(MaxColumnWidth)} is configured, but was {FormColumns}."
                );
            }
        }

        if (HiddenGroups is { Count: > 0 })
        {
            ValidateTokens(HiddenGroups, nameof(HiddenGroups));
        }

        if (HiddenFields is { Count: > 0 })
        {
            ValidateFieldNames(HiddenFields);
        }

        var hasGroupColumns = GroupColumns is { Count: > 0 };
        if (hasGroupColumns)
        {
            ValidateGroupColumns(GroupColumns!, FormColumns);
        }

        var items = FormContext?.Items;
        if (items is null)
        {
            return;
        }

        if (UseColumnStacks)
        {
            _columnStacks = new List<List<IFormItemBase>>(FormColumns);
            for (var i = 0; i < FormColumns; i++)
            {
                _columnStacks.Add([]);
            }
        }

        var visibleItems = new List<IFormItemBase>(items.Count);

        foreach (IFormItemBase item in items)
        {
            var targetColumn = hasGroupColumns ? ResolveColumn(item, GroupColumns!) : 1;

            if (!IsItemVisible(item))
            {
                continue;
            }

            visibleItems.Add(item);

            if (UseColumnStacks)
            {
                _columnStacks[targetColumn - 1].Add(item);
            }
        }

        _visibleItems = visibleItems;
    }

    private bool IsItemVisible(IFormItemBase item) =>
        item switch
        {
            IFormGroup group => !IsGroupHidden(group),
            IFormItem formItem => IsFieldVisible(formItem),
            _ => true,
        };

    private bool IsGroupHidden(IFormGroup group)
    {
        if (HiddenGroups is not { Count: > 0 } || string.IsNullOrWhiteSpace(group.Class))
        {
            return false;
        }

        var tokens = group.Class.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        foreach (var token in tokens)
        {
            if (HiddenGroups.Contains(token))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsFieldVisible(IFormItem item) =>
        HiddenFields is not { Count: > 0 }
        || string.IsNullOrEmpty(item.Field)
        || !HiddenFields.Contains(item.Field);

    private static void ValidateTokens(IEnumerable<string> tokens, string parameterName)
    {
        foreach (var token in tokens)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Any(char.IsWhiteSpace))
            {
                throw new InvalidOperationException(
                    $"Invalid CSS class token '{token}' in {parameterName}. Tokens must be non-empty single CSS class names."
                );
            }
        }
    }

    private static void ValidateFieldNames(IEnumerable<string> fieldNames)
    {
        foreach (var fieldName in fieldNames)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
            {
                throw new InvalidOperationException(
                    $"Invalid field name '{fieldName}' in {nameof(HiddenFields)}. Field names must be non-empty."
                );
            }
        }
    }

    private static void ValidateGroupColumns(
        IReadOnlyDictionary<string, int> groupColumns,
        int formColumns
    )
    {
        ValidateTokens(groupColumns.Keys, nameof(GroupColumns));

        foreach (var (token, column) in groupColumns)
        {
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
