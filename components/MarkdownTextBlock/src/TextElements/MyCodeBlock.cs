// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Markdig.Syntax;
using WinRT;
using Color = Windows.UI.Color;

namespace CommunityToolkit.WinUI.Controls.TextElements;

internal class MyCodeBlock : IAddChild
{
    public TextElement TextElement { get; }

    public MyCodeBlock(CodeBlock codeBlock, MarkdownConfig config)
    {
        var outer = new Paragraph();
        TextElement = outer;

        if (codeBlock.Lines.Lines is not { } lines)
        {
            return;
        }

        var theme = config.Themes;
        var foreground = theme.CodeBlockForeground;
        var background = theme.CodeBlockBackground;
        string? language = config.UseCodeSyntaxHighlighting ? (codeBlock as FencedCodeBlock)?.Info : null;
#if !HAS_UNO
        if (!string.IsNullOrEmpty(language) && new Windows.UI.ViewManagement.AccessibilitySettings().HighContrast)
        {
            language = null;
        }
#endif
        // Match the existing theme and do not share thread-affine XAML brushes across windows.
        var (supportsColors, dark) = GetColorMode(foreground, background);
        bool tryColor = !string.IsNullOrEmpty(language) && supportsColors;
        var brushes = new Dictionary<CodeColor, SolidColorBrush>();
        var text = new RichTextBlock { FontFamily = theme.CodeBlockFontFamily, Foreground = foreground };
        for (int i = 0; i < codeBlock.Lines.Count; i++)
        {
            var row = new Paragraph();
            string source = lines[i].ToString();
            if (tryColor)
            {
                foreach (var token in MarkdownCodeColor.Tokenize(source, language))
                {
                    var run = new Run { Text = source.Substring(token.Start, token.Length) };
                    if (token.Color != CodeColor.Plain)
                    {
                        if (!brushes.TryGetValue(token.Color, out var brush))
                        {
                            brush = new SolidColorBrush(GetSyntaxColor(token.Color, dark));
                            brushes.Add(token.Color, brush);
                        }

                        run.Foreground = brush;
                    }

                    row.Inlines.Add(run);
                }
            }
            else if (source.Length != 0)
            {
                row.Inlines.Add(new Run { Text = source });
            }

            text.Blocks.Add(row);
        }

        outer.Inlines.Add(new InlineUIContainer
        {
            Child = new Border
            {
                Background = background,
                BorderBrush = theme.CodeBlockBorderBrush,
                BorderThickness = theme.CodeBlockBorderThickness,
                Padding = theme.CodeBlockPadding,
                Margin = theme.CodeBlockMargin,
                CornerRadius = theme.CodeBlockCornerRadius,
                Child = text,
            },
        });
    }

    [DynamicWindowsRuntimeCast(typeof(SolidColorBrush))]
    private static (bool SupportsColors, bool Dark) GetColorMode(Brush foreground, Brush background)
    {
        if (foreground is not SolidColorBrush ink)
        {
            return (false, false);
        }

        bool dark = background is SolidColorBrush wash && wash.Color.A == 255
            ? !IsLight(wash.Color)
            : IsLight(ink.Color);
        return (true, dark);
    }

    private static bool IsLight(Color color) => (color.R * 3 + color.G * 6 + color.B) > 1270;

    private static Color GetSyntaxColor(CodeColor color, bool dark) => (color, dark) switch
    {
        (CodeColor.Comment, true) => Color.FromArgb(255, 154, 181, 133),
        (CodeColor.Comment, false) => Color.FromArgb(255, 56, 105, 50),
        (CodeColor.String, true) => Color.FromArgb(255, 236, 179, 153),
        (CodeColor.String, false) => Color.FromArgb(255, 157, 49, 32),
        (CodeColor.Number, true) => Color.FromArgb(255, 182, 211, 163),
        (CodeColor.Number, false) => Color.FromArgb(255, 13, 104, 80),
        (_, true) => Color.FromArgb(255, 142, 199, 249),
        _ => Color.FromArgb(255, 17, 67, 165),
    };

    public void AddChild(IAddChild child)
    {
    }
}
