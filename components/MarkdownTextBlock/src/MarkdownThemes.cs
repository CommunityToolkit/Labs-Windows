// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using WinRT;

namespace CommunityToolkit.WinUI.Controls;

/// <summary>
/// The theme of a <see cref="MarkdownTextBlock"/>. All properties are dependency properties, so they support
/// bindings and theme resources, and the <see cref="MarkdownTextBlock"/> is updated when any of them changes.
/// The brushes that are not set explicitly default to the theme resources of the <see cref="MarkdownTextBlock"/>.
/// </summary>
/// <remarks>
/// The properties are declared in the <c>MarkdownThemes.*.cs</c> files, grouped by the elements they style.
/// </remarks>
public sealed partial class MarkdownThemes : DependencyObject
{
    private const string TextPrimary = "TextFillColorPrimaryBrush";
    private const string CardStroke = "CardStrokeColorDefaultBrush";
    private const string CardBackgroundSecondary = "CardBackgroundFillColorSecondaryBrush";

    /// <summary>
    /// The keys of the default brushes, which are the theme resources they are taken from.
    /// </summary>
    internal static readonly string[] DefaultBrushKeys =
    [
        TextPrimary,
        CardStroke,
        CardBackgroundSecondary,
        "CardBackgroundFillColorDefaultBrush",
        "DividerStrokeColorDefaultBrush",
        "AccentTextFillColorPrimaryBrush"
    ];

    /// <summary>
    /// Raised when any of the properties changes.
    /// </summary>
    internal event EventHandler? Changed;

    /// <summary>
    /// Raised when the <see cref="MarkdownTextBlock"/> that owns these themes stops using them (see <see cref="Owner"/>).
    /// </summary>
    internal event EventHandler? OwnerReleased;

    /// <summary>
    /// Gets or sets the <see cref="MarkdownTextBlock"/> that has these themes in its resources, to get the updates of their theme resources.
    /// A DependencyObject can only be in the resources of one element, so only one of the controls that use shared themes does that.
    /// </summary>
    internal WeakReference<MarkdownTextBlock>? Owner { get; set; }

    /// <summary>
    /// Gets a number that is incremented every time any of the properties changes.
    /// </summary>
    internal int Version { get; private set; }

    /// <summary>
    /// Gets or sets the function that returns the default brush for a key, which follows the theme of the control (see the template of <see cref="MarkdownTextBlock"/>).
    /// Set by the <see cref="MarkdownTextBlock"/> while it renders.
    /// </summary>
    internal Func<string, Brush?>? DefaultBrushProvider { get; set; }

    /// <summary>
    /// Releases the ownership of the themes and notifies that the owner stopped using them.
    /// </summary>
    internal void ReleaseOwner()
    {
        Owner = null;
        OwnerReleased?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Notifies that the owner is not using the themes anymore, but keeps it until another control takes them over.
    /// </summary>
    internal void NotifyOwnerUnloaded()
    {
        OwnerReleased?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Increments the version and raises <see cref="Changed"/> when any of the properties changes.
    /// </summary>
    private static void OnThemePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is MarkdownThemes themes)
        {
            themes.Version++;
            themes.Changed?.Invoke(themes, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Gets the brush set on the property, or the default brush for the given key (a null key stands for a transparent brush).
    /// </summary>
    [DynamicWindowsRuntimeCast(typeof(Brush))]
    private Brush GetBrush(DependencyProperty property, string? defaultBrushKey)
    {
        if (GetValue(property) is Brush brush)
        {
            return brush;
        }

        if (defaultBrushKey is null)
        {
            return new SolidColorBrush(Colors.Transparent);
        }

        if (DefaultBrushProvider?.Invoke(defaultBrushKey) is Brush themedBrush)
        {
            return themedBrush;
        }

        // The themes are not used by a MarkdownTextBlock, so use the resources of the application
        return (Brush)Application.Current.Resources[defaultBrushKey];
    }

    /// <summary>
    /// Gets the font family set on the property, or the default one.
    /// </summary>
    [DynamicWindowsRuntimeCast(typeof(FontFamily))]
    private FontFamily GetFontFamily(DependencyProperty property, string defaultFamily)
    {
        return GetValue(property) as FontFamily ?? new FontFamily(defaultFamily);
    }
}
