// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using WinRT;
#if !WINAPPSDK
using FontWeight = Windows.UI.Text.FontWeight;
using FontWeights = Windows.UI.Text.FontWeights;
#else
using FontWeight = Windows.UI.Text.FontWeight;
using FontWeights = Microsoft.UI.Text.FontWeights;
#endif

namespace CommunityToolkit.WinUI.Controls;

public sealed partial class MarkdownThemes
{
    /// <summary>
    /// Identifies the <see cref="BoldFontWeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BoldFontWeightProperty = DependencyProperty.Register(
        nameof(BoldFontWeight),
        typeof(FontWeight),
        typeof(MarkdownThemes),
        new PropertyMetadata(FontWeights.SemiBold, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="InlineCodeBackground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty InlineCodeBackgroundProperty = DependencyProperty.Register(
        nameof(InlineCodeBackground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="InlineCodeForeground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty InlineCodeForegroundProperty = DependencyProperty.Register(
        nameof(InlineCodeForeground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="InlineCodeBorderBrush"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty InlineCodeBorderBrushProperty = DependencyProperty.Register(
        nameof(InlineCodeBorderBrush),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="InlineCodeBorderThickness"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty InlineCodeBorderThicknessProperty = DependencyProperty.Register(
        nameof(InlineCodeBorderThickness),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(1), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="InlineCodeCornerRadius"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty InlineCodeCornerRadiusProperty = DependencyProperty.Register(
        nameof(InlineCodeCornerRadius),
        typeof(CornerRadius),
        typeof(MarkdownThemes),
        new PropertyMetadata(new CornerRadius(2), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="InlineCodePadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty InlineCodePaddingProperty = DependencyProperty.Register(
        nameof(InlineCodePadding),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="InlineCodeFontSize"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty InlineCodeFontSizeProperty = DependencyProperty.Register(
        nameof(InlineCodeFontSize),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(10d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="InlineCodeFontWeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty InlineCodeFontWeightProperty = DependencyProperty.Register(
        nameof(InlineCodeFontWeight),
        typeof(FontWeight),
        typeof(MarkdownThemes),
        new PropertyMetadata(FontWeights.Normal, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="LinkForeground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LinkForegroundProperty = DependencyProperty.Register(
        nameof(LinkForeground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="ImageMaxWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ImageMaxWidthProperty = DependencyProperty.Register(
        nameof(ImageMaxWidth),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(0d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="ImageMaxHeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ImageMaxHeightProperty = DependencyProperty.Register(
        nameof(ImageMaxHeight),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(0d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="ImageStretch"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ImageStretchProperty = DependencyProperty.Register(
        nameof(ImageStretch),
        typeof(Stretch),
        typeof(MarkdownThemes),
        new PropertyMetadata(Stretch.Uniform, OnThemePropertyChanged));

    /// <summary>
    /// Gets or sets the font weight of bold text.
    /// </summary>
    public FontWeight BoldFontWeight
    {
        get => (FontWeight)GetValue(BoldFontWeightProperty);
        set => SetValue(BoldFontWeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the background of inline code.
    /// </summary>
    public Brush InlineCodeBackground
    {
        get => GetBrush(InlineCodeBackgroundProperty, CardBackgroundSecondary);
        set => SetValue(InlineCodeBackgroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of inline code.
    /// </summary>
    public Brush InlineCodeForeground
    {
        get => GetBrush(InlineCodeForegroundProperty, TextPrimary);
        set => SetValue(InlineCodeForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the border brush of inline code.
    /// </summary>
    public Brush InlineCodeBorderBrush
    {
        get => GetBrush(InlineCodeBorderBrushProperty, CardStroke);
        set => SetValue(InlineCodeBorderBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the border thickness of inline code.
    /// </summary>
    public Thickness InlineCodeBorderThickness
    {
        get => (Thickness)GetValue(InlineCodeBorderThicknessProperty);
        set => SetValue(InlineCodeBorderThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius of inline code.
    /// </summary>
    public CornerRadius InlineCodeCornerRadius
    {
        get => (CornerRadius)GetValue(InlineCodeCornerRadiusProperty);
        set => SetValue(InlineCodeCornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the padding of inline code.
    /// </summary>
    public Thickness InlineCodePadding
    {
        get => (Thickness)GetValue(InlineCodePaddingProperty);
        set => SetValue(InlineCodePaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of inline code.
    /// </summary>
    public double InlineCodeFontSize
    {
        get => (double)GetValue(InlineCodeFontSizeProperty);
        set => SetValue(InlineCodeFontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the font weight of inline code.
    /// </summary>
    public FontWeight InlineCodeFontWeight
    {
        get => (FontWeight)GetValue(InlineCodeFontWeightProperty);
        set => SetValue(InlineCodeFontWeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of links.
    /// </summary>
    public Brush LinkForeground
    {
        get => GetBrush(LinkForegroundProperty, "AccentTextFillColorPrimaryBrush");
        set => SetValue(LinkForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the maximum width of images (0 means no constraint).
    /// </summary>
    public double ImageMaxWidth
    {
        get => (double)GetValue(ImageMaxWidthProperty);
        set => SetValue(ImageMaxWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the maximum height of images (0 means no constraint).
    /// </summary>
    public double ImageMaxHeight
    {
        get => (double)GetValue(ImageMaxHeightProperty);
        set => SetValue(ImageMaxHeightProperty, value);
    }

    /// <summary>
    /// Gets or sets how images are stretched to fill their available space.
    /// </summary>
    public Stretch ImageStretch
    {
        [DynamicWindowsRuntimeCast(typeof(Stretch))]
        get => (Stretch)GetValue(ImageStretchProperty);
        set => SetValue(ImageStretchProperty, value);
    }
}
