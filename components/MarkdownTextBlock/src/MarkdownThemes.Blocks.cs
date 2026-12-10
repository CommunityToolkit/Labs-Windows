// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace CommunityToolkit.WinUI.Controls;

public sealed partial class MarkdownThemes
{
    /// <summary>
    /// Identifies the <see cref="Padding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PaddingProperty = DependencyProperty.Register(
        nameof(Padding),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(8), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="InternalMargin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty InternalMarginProperty = DependencyProperty.Register(
        nameof(InternalMargin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(4), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="CornerRadius"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
        nameof(CornerRadius),
        typeof(CornerRadius),
        typeof(MarkdownThemes),
        new PropertyMetadata(new CornerRadius(4), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="BorderBrush"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BorderBrushProperty = DependencyProperty.Register(
        nameof(BorderBrush),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="ParagraphMargin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ParagraphMarginProperty = DependencyProperty.Register(
        nameof(ParagraphMargin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 8, 0, 8), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="ParagraphLineHeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ParagraphLineHeightProperty = DependencyProperty.Register(
        nameof(ParagraphLineHeight),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(0d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="ListBulletSpacing"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ListBulletSpacingProperty = DependencyProperty.Register(
        nameof(ListBulletSpacing),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(4d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="ListGutterWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ListGutterWidthProperty = DependencyProperty.Register(
        nameof(ListGutterWidth),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(32d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="ListMargin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ListMarginProperty = DependencyProperty.Register(
        nameof(ListMargin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 4, 0, 4), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="CodeBlockBackground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CodeBlockBackgroundProperty = DependencyProperty.Register(
        nameof(CodeBlockBackground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="CodeBlockBorderBrush"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CodeBlockBorderBrushProperty = DependencyProperty.Register(
        nameof(CodeBlockBorderBrush),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="CodeBlockBorderThickness"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CodeBlockBorderThicknessProperty = DependencyProperty.Register(
        nameof(CodeBlockBorderThickness),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(1), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="CodeBlockPadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CodeBlockPaddingProperty = DependencyProperty.Register(
        nameof(CodeBlockPadding),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(8), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="CodeBlockMargin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CodeBlockMarginProperty = DependencyProperty.Register(
        nameof(CodeBlockMargin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 8, 0, 8), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="CodeBlockFontFamily"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CodeBlockFontFamilyProperty = DependencyProperty.Register(
        nameof(CodeBlockFontFamily),
        typeof(FontFamily),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="CodeBlockForeground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CodeBlockForegroundProperty = DependencyProperty.Register(
        nameof(CodeBlockForeground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="CodeBlockCornerRadius"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CodeBlockCornerRadiusProperty = DependencyProperty.Register(
        nameof(CodeBlockCornerRadius),
        typeof(CornerRadius),
        typeof(MarkdownThemes),
        new PropertyMetadata(new CornerRadius(4), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="QuoteBackground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty QuoteBackgroundProperty = DependencyProperty.Register(
        nameof(QuoteBackground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="QuoteBorderBrush"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty QuoteBorderBrushProperty = DependencyProperty.Register(
        nameof(QuoteBorderBrush),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="QuoteBorderThickness"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty QuoteBorderThicknessProperty = DependencyProperty.Register(
        nameof(QuoteBorderThickness),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(4, 0, 0, 0), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="QuoteForeground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty QuoteForegroundProperty = DependencyProperty.Register(
        nameof(QuoteForeground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="QuoteMargin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty QuoteMarginProperty = DependencyProperty.Register(
        nameof(QuoteMargin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 4, 0, 4), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="QuotePadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty QuotePaddingProperty = DependencyProperty.Register(
        nameof(QuotePadding),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(4), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="QuoteCornerRadius"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty QuoteCornerRadiusProperty = DependencyProperty.Register(
        nameof(QuoteCornerRadius),
        typeof(CornerRadius),
        typeof(MarkdownThemes),
        new PropertyMetadata(new CornerRadius(4), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="HorizontalRuleBrush"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HorizontalRuleBrushProperty = DependencyProperty.Register(
        nameof(HorizontalRuleBrush),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="HorizontalRuleThickness"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HorizontalRuleThicknessProperty = DependencyProperty.Register(
        nameof(HorizontalRuleThickness),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(1d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="HorizontalRuleMargin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HorizontalRuleMarginProperty = DependencyProperty.Register(
        nameof(HorizontalRuleMargin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 12, 0, 12), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="TableHeadingBackground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TableHeadingBackgroundProperty = DependencyProperty.Register(
        nameof(TableHeadingBackground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="TableBorderBrush"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TableBorderBrushProperty = DependencyProperty.Register(
        nameof(TableBorderBrush),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="TableBorderThickness"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TableBorderThicknessProperty = DependencyProperty.Register(
        nameof(TableBorderThickness),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(1d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="TableCellPadding"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TableCellPaddingProperty = DependencyProperty.Register(
        nameof(TableCellPadding),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(4), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="TableMargin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TableMarginProperty = DependencyProperty.Register(
        nameof(TableMargin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 8, 0, 8), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="YamlBorderBrush"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty YamlBorderBrushProperty = DependencyProperty.Register(
        nameof(YamlBorderBrush),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="YamlBorderThickness"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty YamlBorderThicknessProperty = DependencyProperty.Register(
        nameof(YamlBorderThickness),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(1), OnThemePropertyChanged));

    /// <summary>
    /// Gets or sets the general padding.
    /// </summary>
    public Thickness Padding
    {
        get => (Thickness)GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the general internal margin.
    /// </summary>
    public Thickness InternalMargin
    {
        get => (Thickness)GetValue(InternalMarginProperty);
        set => SetValue(InternalMarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the general corner radius.
    /// </summary>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the general border brush.
    /// </summary>
    public Brush BorderBrush
    {
        get => GetBrush(BorderBrushProperty, CardStroke);
        set => SetValue(BorderBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of paragraphs.
    /// </summary>
    public Thickness ParagraphMargin
    {
        get => (Thickness)GetValue(ParagraphMarginProperty);
        set => SetValue(ParagraphMarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the line height of paragraphs (0 means the default line height).
    /// </summary>
    public double ParagraphLineHeight
    {
        get => (double)GetValue(ParagraphLineHeightProperty);
        set => SetValue(ParagraphLineHeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the spacing after the bullet of list items.
    /// </summary>
    public double ListBulletSpacing
    {
        get => (double)GetValue(ListBulletSpacingProperty);
        set => SetValue(ListBulletSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets the indentation added for each level of nested lists.
    /// </summary>
    public double ListGutterWidth
    {
        get => (double)GetValue(ListGutterWidthProperty);
        set => SetValue(ListGutterWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of lists.
    /// </summary>
    public Thickness ListMargin
    {
        get => (Thickness)GetValue(ListMarginProperty);
        set => SetValue(ListMarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the background of code blocks.
    /// </summary>
    public Brush CodeBlockBackground
    {
        get => GetBrush(CodeBlockBackgroundProperty, CardBackgroundSecondary);
        set => SetValue(CodeBlockBackgroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the border brush of code blocks.
    /// </summary>
    public Brush CodeBlockBorderBrush
    {
        get => GetBrush(CodeBlockBorderBrushProperty, CardStroke);
        set => SetValue(CodeBlockBorderBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the border thickness of code blocks.
    /// </summary>
    public Thickness CodeBlockBorderThickness
    {
        get => (Thickness)GetValue(CodeBlockBorderThicknessProperty);
        set => SetValue(CodeBlockBorderThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets the padding of code blocks.
    /// </summary>
    public Thickness CodeBlockPadding
    {
        get => (Thickness)GetValue(CodeBlockPaddingProperty);
        set => SetValue(CodeBlockPaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of code blocks.
    /// </summary>
    public Thickness CodeBlockMargin
    {
        get => (Thickness)GetValue(CodeBlockMarginProperty);
        set => SetValue(CodeBlockMarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family of code blocks.
    /// </summary>
    public FontFamily CodeBlockFontFamily
    {
        get => GetFontFamily(CodeBlockFontFamilyProperty, "Consolas");
        set => SetValue(CodeBlockFontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of code blocks.
    /// </summary>
    public Brush CodeBlockForeground
    {
        get => GetBrush(CodeBlockForegroundProperty, TextPrimary);
        set => SetValue(CodeBlockForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius of code blocks.
    /// </summary>
    public CornerRadius CodeBlockCornerRadius
    {
        get => (CornerRadius)GetValue(CodeBlockCornerRadiusProperty);
        set => SetValue(CodeBlockCornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the background of quotes (transparent by default).
    /// </summary>
    public Brush QuoteBackground
    {
        get => GetBrush(QuoteBackgroundProperty, null);
        set => SetValue(QuoteBackgroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the border brush of quotes.
    /// </summary>
    public Brush QuoteBorderBrush
    {
        get => GetBrush(QuoteBorderBrushProperty, CardStroke);
        set => SetValue(QuoteBorderBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the border thickness of quotes.
    /// </summary>
    public Thickness QuoteBorderThickness
    {
        get => (Thickness)GetValue(QuoteBorderThicknessProperty);
        set => SetValue(QuoteBorderThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of quotes.
    /// </summary>
    public Brush QuoteForeground
    {
        get => GetBrush(QuoteForegroundProperty, TextPrimary);
        set => SetValue(QuoteForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of quotes.
    /// </summary>
    public Thickness QuoteMargin
    {
        get => (Thickness)GetValue(QuoteMarginProperty);
        set => SetValue(QuoteMarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the padding of quotes.
    /// </summary>
    public Thickness QuotePadding
    {
        get => (Thickness)GetValue(QuotePaddingProperty);
        set => SetValue(QuotePaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius of quotes.
    /// </summary>
    public CornerRadius QuoteCornerRadius
    {
        get => (CornerRadius)GetValue(QuoteCornerRadiusProperty);
        set => SetValue(QuoteCornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the brush of horizontal rules.
    /// </summary>
    public Brush HorizontalRuleBrush
    {
        get => GetBrush(HorizontalRuleBrushProperty, "DividerStrokeColorDefaultBrush");
        set => SetValue(HorizontalRuleBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the thickness of horizontal rules.
    /// </summary>
    public double HorizontalRuleThickness
    {
        get => (double)GetValue(HorizontalRuleThicknessProperty);
        set => SetValue(HorizontalRuleThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of horizontal rules.
    /// </summary>
    public Thickness HorizontalRuleMargin
    {
        get => (Thickness)GetValue(HorizontalRuleMarginProperty);
        set => SetValue(HorizontalRuleMarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the background of table headings.
    /// </summary>
    public Brush TableHeadingBackground
    {
        get => GetBrush(TableHeadingBackgroundProperty, "CardBackgroundFillColorDefaultBrush");
        set => SetValue(TableHeadingBackgroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the border brush of tables.
    /// </summary>
    public Brush TableBorderBrush
    {
        get => GetBrush(TableBorderBrushProperty, CardStroke);
        set => SetValue(TableBorderBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the border thickness of tables.
    /// </summary>
    public double TableBorderThickness
    {
        get => (double)GetValue(TableBorderThicknessProperty);
        set => SetValue(TableBorderThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets the padding of table cells.
    /// </summary>
    public Thickness TableCellPadding
    {
        get => (Thickness)GetValue(TableCellPaddingProperty);
        set => SetValue(TableCellPaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of tables.
    /// </summary>
    public Thickness TableMargin
    {
        get => (Thickness)GetValue(TableMarginProperty);
        set => SetValue(TableMarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the border brush of YAML front matter (not currently used).
    /// </summary>
    public Brush YamlBorderBrush
    {
        get => GetBrush(YamlBorderBrushProperty, CardStroke);
        set => SetValue(YamlBorderBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the border thickness of YAML front matter (not currently used).
    /// </summary>
    public Thickness YamlBorderThickness
    {
        get => (Thickness)GetValue(YamlBorderThicknessProperty);
        set => SetValue(YamlBorderThicknessProperty, value);
    }
}
