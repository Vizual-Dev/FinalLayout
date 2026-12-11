using Bunit;
using FinalLayout.Components.Forms;
using FinalLayout.Extensions;
using FinalLayout.Pages.Onboarding;
using FinalLayout.State;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Telerik.Blazor.Components;
using Xunit;

namespace FinalLayout.Tests;

public class VizualFormItemsTemplateTests
{
    private sealed class SampleModel
    {
        public string? First { get; set; }
        public string? Second { get; set; }
        public string? Third { get; set; }
        public string? Standalone { get; set; }
    }

    private static OnboardPersonCommand CreateCommand() =>
        new()
        {
            FirstName = "Ada",
            Surname = "Lovelace",
            Email = "ada@example.com",
            OrganisationStructureId = 1,
            PositionId = Guid.NewGuid(),
            PositionTypeId = 1,
        };

    private static BunitContext CreateTelerikContext()
    {
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddTelerikBlazor();
        context.Services.AddSingleton<Lookups>();
        context.Services.AddObservableState<ResponsiveState>();
        return context;
    }

    private static IRenderedComponent<TelerikRootComponent> RenderFormWithTemplate(
        BunitContext context,
        int columns,
        IReadOnlyDictionary<string, int>? groupColumns,
        RenderFragment formItems,
        int? maxColumnWidth = null
    )
    {
        var model = new SampleModel();

        return context.Render<TelerikRootComponent>(root =>
            root.AddChildContent<TelerikForm>(form =>
                form.Add(p => p.Model, model)
                    .Add(p => p.Columns, columns)
                    .Add(p => p.FormItems, formItems)
                    .Add(
                        p => p.FormItemsTemplate,
                        formContext =>
                            builder =>
                            {
                                builder.OpenComponent<VizualFormItemsTemplate>(0);
                                builder.AddAttribute(
                                    1,
                                    nameof(VizualFormItemsTemplate.FormContext),
                                    formContext
                                );
                                builder.AddAttribute(
                                    2,
                                    nameof(VizualFormItemsTemplate.FormColumns),
                                    columns
                                );
                                builder.AddAttribute(
                                    3,
                                    nameof(VizualFormItemsTemplate.GroupColumns),
                                    groupColumns
                                );
                                builder.AddAttribute(
                                    4,
                                    nameof(VizualFormItemsTemplate.MaxColumnWidth),
                                    maxColumnWidth
                                );
                                builder.CloseComponent();
                            }
                    )
            )
        );
    }

    [Fact]
    public async Task ContactDetailsWizardStepPlacesGroupsInConfiguredColumnsAndTransitionsResponsively()
    {
        await using var context = CreateTelerikContext();
        var responsiveState = context.Services.GetRequiredService<ResponsiveState>();
        responsiveState.IsLargeUp = true;

        var cut = context.Render<TelerikRootComponent>(root =>
            root.AddChildContent<ContactDetailsWizardStep>(step =>
                step.Add(p => p.Input, CreateCommand())
            )
        );

        var columns = cut.FindAll(".vizual-form-column");
        Assert.Equal(2, columns.Count);
        Assert.Contains(
            "--vizual-form-column-max-width: 400px;",
            cut.Find(".vizual-form-width-limit").GetAttribute("style")
        );

        var col1Legends = columns[0]
            .QuerySelectorAll("legend")
            .Select(e => e.TextContent.Trim())
            .ToArray();
        var col2Legends = columns[1]
            .QuerySelectorAll("legend")
            .Select(e => e.TextContent.Trim())
            .ToArray();

        Assert.Equal(["Address"], col1Legends);
        Assert.Equal(["Personal", "Work"], col2Legends);
        Assert.Contains("contact-address-group", columns[0].QuerySelector(".well")!.ClassList);

        await cut.InvokeAsync(() => responsiveState.IsLargeUp = false);

        cut.WaitForAssertion(() =>
        {
            Assert.Empty(cut.FindAll(".vizual-form-columns"));
            Assert.Contains(
                "--vizual-form-column-max-width: 400px;",
                cut.Find(".vizual-form-width-limit").GetAttribute("style")
            );
            var legends = cut.FindAll("legend").Select(e => e.TextContent.Trim()).ToArray();
            Assert.Equal(["Address", "Personal", "Work"], legends);

            var wells = cut.FindAll(".well");
            Assert.Equal(3, wells.Count);
            Assert.DoesNotContain("k-mt-4", wells[0].ClassList);
            Assert.Contains("k-mt-4", wells[1].ClassList);
            Assert.Contains("k-mt-4", wells[2].ClassList);
        });

        await cut.InvokeAsync(() => responsiveState.IsLargeUp = true);

        cut.WaitForAssertion(() =>
        {
            var updatedColumns = cut.FindAll(".vizual-form-column");
            Assert.Equal(2, updatedColumns.Count);
            Assert.Contains(
                "--vizual-form-column-max-width: 400px;",
                cut.Find(".vizual-form-width-limit").GetAttribute("style")
            );
            Assert.Equal(
                ["Address"],
                updatedColumns[0]
                    .QuerySelectorAll("legend")
                    .Select(e => e.TextContent.Trim())
                    .ToArray()
            );
            Assert.Equal(
                ["Personal", "Work"],
                updatedColumns[1]
                    .QuerySelectorAll("legend")
                    .Select(e => e.TextContent.Trim())
                    .ToArray()
            );
        });
    }

    [Fact]
    public async Task ExactCssTokenMatchingIgnoresSubstringsAndLabels()
    {
        await using var context = CreateTelerikContext();
        var mapping = new Dictionary<string, int>(StringComparer.Ordinal) { ["work"] = 2 };

        var cut = RenderFormWithTemplate(context, columns: 2, mapping, builder =>
        {
            builder.OpenComponent<FormGroup>(0);
            builder.AddAttribute(1, nameof(FormGroup.LabelText), "work");
            builder.AddAttribute(2, nameof(FormGroup.Class), "work-extra mywork");
            builder.AddAttribute(
                3,
                nameof(FormGroup.ChildContent),
                (RenderFragment)(
                    b =>
                    {
                        b.OpenComponent<FormItem>(0);
                        b.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.First));
                        b.CloseComponent();
                    }
                )
            );
            builder.CloseComponent();

            builder.OpenComponent<FormGroup>(4);
            builder.AddAttribute(5, nameof(FormGroup.LabelText), "Actual Work");
            builder.AddAttribute(6, nameof(FormGroup.Class), "extra-class work another-class");
            builder.AddAttribute(
                7,
                nameof(FormGroup.ChildContent),
                (RenderFragment)(
                    b =>
                    {
                        b.OpenComponent<FormItem>(0);
                        b.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.Second));
                        b.CloseComponent();
                    }
                )
            );
            builder.CloseComponent();
        });

        var columns = cut.FindAll(".vizual-form-column");
        Assert.Equal(2, columns.Count);
        Assert.Equal(
            ["work"],
            columns[0].QuerySelectorAll("legend").Select(e => e.TextContent.Trim()).ToArray()
        );
        Assert.Equal(
            ["Actual Work"],
            columns[1].QuerySelectorAll("legend").Select(e => e.TextContent.Trim()).ToArray()
        );
    }

    [Fact]
    public async Task UnmappedGroupsAndStandaloneItemsDefaultToColumnOneInDeclarationOrder()
    {
        await using var context = CreateTelerikContext();
        var mapping = new Dictionary<string, int>(StringComparer.Ordinal) { ["right-group"] = 2 };

        var cut = RenderFormWithTemplate(context, columns: 2, mapping, builder =>
        {
            builder.OpenComponent<FormGroup>(0);
            builder.AddAttribute(1, nameof(FormGroup.LabelText), "Right");
            builder.AddAttribute(2, nameof(FormGroup.Class), "right-group");
            builder.AddAttribute(
                3,
                nameof(FormGroup.ChildContent),
                (RenderFragment)(
                    b =>
                    {
                        b.OpenComponent<FormItem>(0);
                        b.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.First));
                        b.CloseComponent();
                    }
                )
            );
            builder.CloseComponent();

            builder.OpenComponent<FormItem>(4);
            builder.AddAttribute(5, nameof(FormItem.Field), nameof(SampleModel.Standalone));
            builder.AddAttribute(6, nameof(FormItem.LabelText), "Standalone Field");
            builder.CloseComponent();

            builder.OpenComponent<FormGroup>(7);
            builder.AddAttribute(8, nameof(FormGroup.LabelText), "Unmapped");
            builder.AddAttribute(
                9,
                nameof(FormGroup.ChildContent),
                (RenderFragment)(
                    b =>
                    {
                        b.OpenComponent<FormItem>(0);
                        b.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.Second));
                        b.CloseComponent();
                    }
                )
            );
            builder.CloseComponent();
        });

        var columns = cut.FindAll(".vizual-form-column");
        Assert.Equal(2, columns.Count);

        var col1Children = columns[0].Children;
        Assert.Equal(2, col1Children.Length);
        Assert.Contains("form-item-wrapper", col1Children[0].ClassList);
        Assert.Contains("Standalone Field", col1Children[0].TextContent);
        Assert.Contains("well", col1Children[1].ClassList);
        Assert.Equal("Unmapped", col1Children[1].QuerySelector("legend")!.TextContent.Trim());

        Assert.Equal(
            ["Right"],
            columns[1].QuerySelectorAll("legend").Select(e => e.TextContent.Trim()).ToArray()
        );
    }

    [Fact]
    public async Task SingleColumnPreservesDeclarationOrderWhenMappedToHigherColumns()
    {
        await using var context = CreateTelerikContext();
        var mapping = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["first-group"] = 2,
            ["second-group"] = 1,
            ["third-group"] = 2,
        };

        var cut = RenderFormWithTemplate(context, columns: 1, mapping, builder =>
        {
            builder.OpenComponent<FormGroup>(0);
            builder.AddAttribute(1, nameof(FormGroup.LabelText), "First");
            builder.AddAttribute(2, nameof(FormGroup.Class), "first-group");
            builder.AddAttribute(
                3,
                nameof(FormGroup.ChildContent),
                (RenderFragment)(
                    b =>
                    {
                        b.OpenComponent<FormItem>(0);
                        b.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.First));
                        b.CloseComponent();
                    }
                )
            );
            builder.CloseComponent();

            builder.OpenComponent<FormGroup>(4);
            builder.AddAttribute(5, nameof(FormGroup.LabelText), "Second");
            builder.AddAttribute(6, nameof(FormGroup.Class), "second-group");
            builder.AddAttribute(
                7,
                nameof(FormGroup.ChildContent),
                (RenderFragment)(
                    b =>
                    {
                        b.OpenComponent<FormItem>(0);
                        b.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.Second));
                        b.CloseComponent();
                    }
                )
            );
            builder.CloseComponent();

            builder.OpenComponent<FormGroup>(8);
            builder.AddAttribute(9, nameof(FormGroup.LabelText), "Third");
            builder.AddAttribute(10, nameof(FormGroup.Class), "third-group");
            builder.AddAttribute(
                11,
                nameof(FormGroup.ChildContent),
                (RenderFragment)(
                    b =>
                    {
                        b.OpenComponent<FormItem>(0);
                        b.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.Third));
                        b.CloseComponent();
                    }
                )
            );
            builder.CloseComponent();
        });

        Assert.Empty(cut.FindAll(".vizual-form-columns"));
        var legends = cut.FindAll("legend").Select(e => e.TextContent.Trim()).ToArray();
        Assert.Equal(["First", "Second", "Third"], legends);
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(-1, 1)]
    [InlineData(3, 2)]
    public async Task InvalidColumnNumbersThrowInvalidOperationException(
        int mappedColumn,
        int formColumns
    )
    {
        await using var context = CreateTelerikContext();
        var mapping = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["group-a"] = mappedColumn,
        };

        Assert.Throws<InvalidOperationException>(() =>
            RenderFormWithTemplate(context, columns: formColumns, mapping, builder =>
            {
                builder.OpenComponent<FormGroup>(0);
                builder.AddAttribute(1, nameof(FormGroup.LabelText), "Group A");
                builder.AddAttribute(2, nameof(FormGroup.Class), "group-a");
                builder.AddAttribute(
                    3,
                    nameof(FormGroup.ChildContent),
                    (RenderFragment)(
                        b =>
                        {
                            b.OpenComponent<FormItem>(0);
                            b.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.First));
                            b.CloseComponent();
                        }
                    )
                );
                builder.CloseComponent();
            })
        );
    }

    [Fact]
    public async Task GroupMatchingMultipleConfiguredTokensThrowsInvalidOperationException()
    {
        await using var context = CreateTelerikContext();
        var mapping = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["group-a"] = 1,
            ["group-b"] = 2,
        };

        Assert.Throws<InvalidOperationException>(() =>
            RenderFormWithTemplate(context, columns: 2, mapping, builder =>
            {
                builder.OpenComponent<FormGroup>(0);
                builder.AddAttribute(1, nameof(FormGroup.LabelText), "Ambiguous");
                builder.AddAttribute(2, nameof(FormGroup.Class), "group-a group-b");
                builder.AddAttribute(
                    3,
                    nameof(FormGroup.ChildContent),
                    (RenderFragment)(
                        b =>
                        {
                            b.OpenComponent<FormItem>(0);
                            b.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.First));
                            b.CloseComponent();
                        }
                    )
                );
                builder.CloseComponent();
            })
        );
    }

    [Fact]
    public async Task WhoWizardStepConstrainsEachColumnWithoutColumnStacks()
    {
        await using var context = CreateTelerikContext();
        var responsiveState = context.Services.GetRequiredService<ResponsiveState>();
        responsiveState.IsLargeUp = true;

        var cut = context.Render<TelerikRootComponent>(root =>
            root.AddChildContent<WhoWizardStep>(step => step.Add(p => p.Input, CreateCommand()))
        );

        Assert.Empty(cut.FindAll(".vizual-form-columns"));
        Assert.Empty(cut.FindAll(".vizual-form-column"));
        var layout = cut.Find(".vizual-form-width-limit");
        Assert.Equal("3", layout.GetAttribute("data-columns"));
        Assert.Contains("--vizual-form-column-max-width: 800px;", layout.GetAttribute("style"));
        var legends = layout.QuerySelectorAll("legend").Select(e => e.TextContent.Trim()).ToArray();
        Assert.Equal(["Personal Details", "Gender Identity", "Personal Details"], legends);
        var wells = layout.QuerySelectorAll(".well");
        Assert.DoesNotContain("k-mt-4", wells[0].ClassList);
        Assert.DoesNotContain("k-mt-4", wells[1].ClassList);
        Assert.DoesNotContain("k-mt-4", wells[2].ClassList);
    }

    [Fact]
    public async Task UnconfiguredFormsPreserveOriginalDefaultLayout()
    {
        await using var context = CreateTelerikContext();
        var cut = RenderFormWithTemplate(context, columns: 2, groupColumns: null, builder =>
        {
            builder.OpenComponent<FormItem>(0);
            builder.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.Standalone));
            builder.CloseComponent();
        });

        Assert.Empty(cut.FindAll(".vizual-form-width-limit"));
        Assert.Empty(cut.FindAll(".vizual-form-columns"));
        Assert.Single(cut.FindAll(".k-form-layout > .form-item-wrapper"));
    }

    [Theory]
    [InlineData(1, 800)]
    [InlineData(2, 800)]
    [InlineData(3, 800)]
    [InlineData(3, 400)]
    public async Task ColumnWidthIsNotDividedByColumnCountWithoutGroupMapping(
        int columns,
        int maxColumnWidth
    )
    {
        await using var context = CreateTelerikContext();
        var cut = RenderFormWithTemplate(
            context,
            columns,
            groupColumns: null,
            builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.Standalone));
                builder.CloseComponent();
            },
            maxColumnWidth: maxColumnWidth
        );

        var layout = cut.Find(".k-form-layout > .vizual-form-width-limit");
        Assert.Contains(
            $"--vizual-form-column-max-width: {maxColumnWidth}px;",
            layout.GetAttribute("style")
        );
        Assert.Equal(columns.ToString(), layout.GetAttribute("data-columns"));
        Assert.Single(layout.QuerySelectorAll(".form-item-wrapper"));
        Assert.Empty(cut.FindAll(".vizual-form-column"));
    }

    [Fact]
    public async Task ColumnWidthUpdatesIndependentlyAndCanBeRemoved()
    {
        await using var context = CreateTelerikContext();
        RenderFragment items = builder =>
        {
            builder.OpenComponent<FormItem>(0);
            builder.AddAttribute(1, nameof(FormItem.Field), nameof(SampleModel.Standalone));
            builder.CloseComponent();
        };
        var first = RenderFormWithTemplate(context, 2, null, items, maxColumnWidth: 800);
        var second = RenderFormWithTemplate(context, 2, null, items, maxColumnWidth: 400);
        var template = first.FindComponent<VizualFormItemsTemplate>();

        Assert.Contains(
            "--vizual-form-column-max-width: 800px;",
            first.Find(".vizual-form-width-limit").GetAttribute("style")
        );
        template.Render(parameters =>
            parameters.Add(p => p.MaxColumnWidth, 1000).Add(p => p.FormColumns, 3)
        );

        Assert.Contains(
            "--vizual-form-column-max-width: 1000px;",
            first.Find(".vizual-form-width-limit").GetAttribute("style")
        );
        Assert.Equal("3", first.Find(".vizual-form-width-limit").GetAttribute("data-columns"));
        Assert.Contains(
            "--vizual-form-column-max-width: 400px;",
            second.Find(".vizual-form-width-limit").GetAttribute("style")
        );

        template.Render(parameters => parameters.Add(p => p.FormColumns, 1));

        Assert.Contains(
            "--vizual-form-column-max-width: 1000px;",
            first.Find(".vizual-form-width-limit").GetAttribute("style")
        );

        template.Render(parameters => parameters.Add(p => p.MaxColumnWidth, null));

        Assert.Empty(first.FindAll(".vizual-form-width-limit"));
        Assert.Single(first.FindAll(".k-form-layout > .form-item-wrapper"));
        Assert.Single(second.FindAll(".vizual-form-width-limit"));
    }

    [Theory]
    [InlineData(0, 1, nameof(VizualFormItemsTemplate.MaxColumnWidth))]
    [InlineData(-1, 2, nameof(VizualFormItemsTemplate.MaxColumnWidth))]
    [InlineData(800, 0, nameof(VizualFormItemsTemplate.FormColumns))]
    [InlineData(800, -1, nameof(VizualFormItemsTemplate.FormColumns))]
    public async Task InvalidWidthConfigurationThrows(
        int maxColumnWidth,
        int columns,
        string invalidParameter
    )
    {
        await using var context = CreateTelerikContext();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            context.Render<VizualFormItemsTemplate>(parameters =>
                parameters.Add(p => p.MaxColumnWidth, maxColumnWidth).Add(p => p.FormColumns, columns)
            )
        );

        Assert.Contains(invalidParameter, exception.Message);
    }

    [Fact]
    public async Task PositionWizardStepOmitsHiddenGroupAndHiddenAgencyFieldFromDom()
    {
        await using var context = CreateTelerikContext();
        var responsiveState = context.Services.GetRequiredService<ResponsiveState>();
        responsiveState.IsLargeUp = true;

        var command = CreateCommand();
        command.OrganisationStructureId = 0;
        command.PositionTypeId = 3;

        var cut = context.Render<TelerikRootComponent>(root =>
            root.AddChildContent<PositionWizardStep>(step => step.Add(p => p.Input, command))
        );

        var columns = cut.FindAll(".vizual-form-column");
        Assert.Equal(2, columns.Count);
        Assert.Equal(
            ["Entry Point"],
            columns[0].QuerySelectorAll("legend").Select(e => e.TextContent.Trim()).ToArray()
        );
        Assert.Equal(
            ["Dates"],
            columns[1].QuerySelectorAll("legend").Select(e => e.TextContent.Trim()).ToArray()
        );
        Assert.Empty(cut.FindAll(".position-group"));

        command.OrganisationStructureId = 1;
        await cut.InvokeAsync(() => responsiveState.IsLargeUp = false);
        await cut.InvokeAsync(() => responsiveState.IsLargeUp = true);

        cut.WaitForAssertion(() =>
        {
            var updatedColumns = cut.FindAll(".vizual-form-column");
            Assert.Equal(
                ["Entry Point", "Position Details"],
                updatedColumns[0]
                    .QuerySelectorAll("legend")
                    .Select(e => e.TextContent.Trim())
                    .ToArray()
            );
            Assert.Empty(cut.FindAll("label[for='agencyId']"));
        });

        command.PositionTypeId = 1;
        await cut.InvokeAsync(() => responsiveState.IsLargeUp = false);
        await cut.InvokeAsync(() => responsiveState.IsLargeUp = true);

        cut.WaitForAssertion(() =>
        {
            Assert.Single(cut.FindAll("label[for='agencyId']"));
        });
    }

    [Fact]
    public async Task HiddenFirstGroupDoesNotApplyTopMarginToFirstVisibleGroupInSingleColumn()
    {
        await using var context = CreateTelerikContext();
        var hiddenGroups = new HashSet<string>(StringComparer.Ordinal) { "group-a" };

        var cut = context.Render<TelerikRootComponent>(root =>
            root.AddChildContent<TelerikForm>(form =>
                form.Add(p => p.Model, new SampleModel())
                    .Add(p => p.Columns, 1)
                    .Add(
                        p => p.FormItems,
                        builder =>
                        {
                            builder.OpenComponent<FormGroup>(0);
                            builder.AddAttribute(1, nameof(FormGroup.LabelText), "Hidden");
                            builder.AddAttribute(2, nameof(FormGroup.Class), "group-a");
                            builder.AddAttribute(
                                3,
                                nameof(FormGroup.ChildContent),
                                (RenderFragment)(
                                    b =>
                                    {
                                        b.OpenComponent<FormItem>(0);
                                        b.AddAttribute(
                                            1,
                                            nameof(FormItem.Field),
                                            nameof(SampleModel.First)
                                        );
                                        b.CloseComponent();
                                    }
                                )
                            );
                            builder.CloseComponent();

                            builder.OpenComponent<FormGroup>(4);
                            builder.AddAttribute(5, nameof(FormGroup.LabelText), "Visible First");
                            builder.AddAttribute(6, nameof(FormGroup.Class), "group-b");
                            builder.AddAttribute(
                                7,
                                nameof(FormGroup.ChildContent),
                                (RenderFragment)(
                                    b =>
                                    {
                                        b.OpenComponent<FormItem>(0);
                                        b.AddAttribute(
                                            1,
                                            nameof(FormItem.Field),
                                            nameof(SampleModel.Second)
                                        );
                                        b.CloseComponent();
                                    }
                                )
                            );
                            builder.CloseComponent();

                            builder.OpenComponent<FormGroup>(8);
                            builder.AddAttribute(9, nameof(FormGroup.LabelText), "Visible Second");
                            builder.AddAttribute(10, nameof(FormGroup.Class), "group-c");
                            builder.AddAttribute(
                                11,
                                nameof(FormGroup.ChildContent),
                                (RenderFragment)(
                                    b =>
                                    {
                                        b.OpenComponent<FormItem>(0);
                                        b.AddAttribute(
                                            1,
                                            nameof(FormItem.Field),
                                            nameof(SampleModel.Third)
                                        );
                                        b.CloseComponent();
                                    }
                                )
                            );
                            builder.CloseComponent();
                        }
                    )
                    .Add(
                        p => p.FormItemsTemplate,
                        formContext =>
                            builder =>
                            {
                                builder.OpenComponent<VizualFormItemsTemplate>(0);
                                builder.AddAttribute(
                                    1,
                                    nameof(VizualFormItemsTemplate.FormContext),
                                    formContext
                                );
                                builder.AddAttribute(
                                    2,
                                    nameof(VizualFormItemsTemplate.FormColumns),
                                    1
                                );
                                builder.AddAttribute(
                                    3,
                                    nameof(VizualFormItemsTemplate.HiddenGroups),
                                    hiddenGroups
                                );
                                builder.CloseComponent();
                            }
                    )
            )
        );

        var wells = cut.FindAll(".well");
        Assert.Equal(2, wells.Count);
        Assert.DoesNotContain("k-mt-4", wells[0].ClassList);
        Assert.Contains("k-mt-4", wells[1].ClassList);
        Assert.Equal(
            ["Visible First", "Visible Second"],
            cut.FindAll("legend").Select(e => e.TextContent.Trim()).ToArray()
        );
    }
}
