// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace MarkdownTextBlockExperiment.Samples;

/// <summary>
/// A sample showing how to use theme resources in the theme of the MarkdownTextBlock control, so that they follow the theme of the app.
/// </summary>
[ToolkitSample(id: nameof(MarkdownTextBlockThemeResourceSample), "Theme resources", description: "A sample showing how the theme of the control can use theme resources, which are updated when the app switches between the light and dark themes.")]
public sealed partial class MarkdownTextBlockThemeResourceSample : Page
{
    public MarkdownTextBlockThemeResourceSample()
    {
        this.InitializeComponent();
    }

    public string MarkdownText { get; } =
        """
        # Theme resources

        The colors in this theme are set with `{ThemeResource}` markup extensions, so they are updated when the theme changes.

        ## Switch between light and dark

        Use the theme button of the sample to see the colors change.

        ### Inline code

        Some `inline code` with a themed background and border.

        > A quote with a themed border and foreground.

        | Feature | Notes |
        |---------|-------|
        | Headings | Themed foreground |
        | Tables | Themed border |

        A [themed link](https://github.com/CommunityToolkit/Labs-Windows).
        """;
}
