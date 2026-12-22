// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace CommunityToolkit.WinUI.Controls;

public record MarkdownConfig
{
    /// <summary>
    /// Gets or sets the base URL used to resolve relative links and images.
    /// </summary>
    public string? BaseUrl { get; set; }

    /// <summary>
    /// Gets or sets the <see cref="IImageProvider"/> used to load images.
    /// </summary>
    public IImageProvider? ImageProvider { get; set; }

    /// <summary>
    /// Gets or sets the <see cref="ISVGRenderer"/> used to render SVG images.
    /// </summary>
    public ISVGRenderer? SVGRenderer { get; set; }

    /// <summary>
    /// Gets or sets whether fenced code blocks with a recognized language use syntax colors.
    /// The default is <see langword="false"/>.
    /// </summary>
    public bool UseCodeSyntaxHighlighting { get; set; }

    /// <summary>
    /// Gets or sets the <see cref="MarkdownThemes"/> that define the styles of the markdown elements.
    /// </summary>
    // The themes are created when they are needed, as they can only be used from the UI thread
    public MarkdownThemes Themes
    {
        get => field ??= new();
        set => field = value;
    }
}
