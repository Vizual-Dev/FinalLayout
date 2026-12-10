using FinalLayout.State;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components.Common.Trees.Models;

namespace FinalLayout.Pages;

public partial class OrganisationFilter
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [CascadingParameter]
    public ResponsiveState ResponsiveState { get; set; } = default!;

    private IEnumerable<TreeItem> FlatData { get; set; } = [];
    private IEnumerable<object> ExpandedItems { get; set; } = [];

    private bool IsLargeScreen => ResponsiveState.IsLargeUp;

    protected override void OnInitialized()
    {
        FlatData =
        [
            new TreeItem()
            {
                Id = 1,
                Text = "Group",
                ParentId = null,
                HasChildren = true,
            },
            new TreeItem()
            {
                Id = 2,
                Text = "Vizual",
                ParentId = 1,
                HasChildren = true,
            },
            new TreeItem()
            {
                Id = 3,
                Text = "Stoke",
                ParentId = 2,
                HasChildren = false,
            },
        ];

        ExpandedItems = FlatData;
    }
}
