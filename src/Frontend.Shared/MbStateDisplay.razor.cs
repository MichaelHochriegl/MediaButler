using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Frontend.Shared;

public partial class MbStateDisplay : ComponentBase
{
    [Parameter, EditorRequired] public required string Icon { get; set; }

    [Parameter, EditorRequired] public required string Title { get; set; }

    [Parameter] public string? Description { get; set; }

    [Parameter] public Color Color { get; set; } = Color.Secondary;

    [Parameter] public RenderFragment? ChildContent { get; set; }

    private string IconContainerStyle =>
        Color switch
        {
            Color.Error =>
                "background: color-mix(in srgb, var(--mud-palette-error) 9%, transparent); border-color: transparent;",

            Color.Warning =>
                "background: color-mix(in srgb, var(--mud-palette-warning) 9%, transparent); border-color: transparent;",

            _ => string.Empty
        };
}