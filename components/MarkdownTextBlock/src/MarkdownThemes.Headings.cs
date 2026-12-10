// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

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
    /// Identifies the <see cref="H1FontSize"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H1FontSizeProperty = DependencyProperty.Register(
        nameof(H1FontSize),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(22d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H2FontSize"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H2FontSizeProperty = DependencyProperty.Register(
        nameof(H2FontSize),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(20d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H3FontSize"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H3FontSizeProperty = DependencyProperty.Register(
        nameof(H3FontSize),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(18d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H4FontSize"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H4FontSizeProperty = DependencyProperty.Register(
        nameof(H4FontSize),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(16d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H5FontSize"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H5FontSizeProperty = DependencyProperty.Register(
        nameof(H5FontSize),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(14d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H6FontSize"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H6FontSizeProperty = DependencyProperty.Register(
        nameof(H6FontSize),
        typeof(double),
        typeof(MarkdownThemes),
        new PropertyMetadata(12d, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H1Foreground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H1ForegroundProperty = DependencyProperty.Register(
        nameof(H1Foreground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H2Foreground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H2ForegroundProperty = DependencyProperty.Register(
        nameof(H2Foreground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H3Foreground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H3ForegroundProperty = DependencyProperty.Register(
        nameof(H3Foreground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H4Foreground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H4ForegroundProperty = DependencyProperty.Register(
        nameof(H4Foreground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H5Foreground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H5ForegroundProperty = DependencyProperty.Register(
        nameof(H5Foreground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H6Foreground"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H6ForegroundProperty = DependencyProperty.Register(
        nameof(H6Foreground),
        typeof(Brush),
        typeof(MarkdownThemes),
        new PropertyMetadata(null, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H1FontWeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H1FontWeightProperty = DependencyProperty.Register(
        nameof(H1FontWeight),
        typeof(FontWeight),
        typeof(MarkdownThemes),
        new PropertyMetadata(FontWeights.SemiBold, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H2FontWeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H2FontWeightProperty = DependencyProperty.Register(
        nameof(H2FontWeight),
        typeof(FontWeight),
        typeof(MarkdownThemes),
        new PropertyMetadata(FontWeights.SemiBold, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H3FontWeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H3FontWeightProperty = DependencyProperty.Register(
        nameof(H3FontWeight),
        typeof(FontWeight),
        typeof(MarkdownThemes),
        new PropertyMetadata(FontWeights.SemiBold, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H4FontWeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H4FontWeightProperty = DependencyProperty.Register(
        nameof(H4FontWeight),
        typeof(FontWeight),
        typeof(MarkdownThemes),
        new PropertyMetadata(FontWeights.SemiBold, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H5FontWeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H5FontWeightProperty = DependencyProperty.Register(
        nameof(H5FontWeight),
        typeof(FontWeight),
        typeof(MarkdownThemes),
        new PropertyMetadata(FontWeights.SemiBold, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H6FontWeight"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H6FontWeightProperty = DependencyProperty.Register(
        nameof(H6FontWeight),
        typeof(FontWeight),
        typeof(MarkdownThemes),
        new PropertyMetadata(FontWeights.SemiBold, OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H1Margin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H1MarginProperty = DependencyProperty.Register(
        nameof(H1Margin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 16, 0, 0), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H2Margin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H2MarginProperty = DependencyProperty.Register(
        nameof(H2Margin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 16, 0, 0), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H3Margin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H3MarginProperty = DependencyProperty.Register(
        nameof(H3Margin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 16, 0, 0), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H4Margin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H4MarginProperty = DependencyProperty.Register(
        nameof(H4Margin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 16, 0, 0), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H5Margin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H5MarginProperty = DependencyProperty.Register(
        nameof(H5Margin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 8, 0, 0), OnThemePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="H6Margin"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty H6MarginProperty = DependencyProperty.Register(
        nameof(H6Margin),
        typeof(Thickness),
        typeof(MarkdownThemes),
        new PropertyMetadata(new Thickness(0, 8, 0, 0), OnThemePropertyChanged));

    /// <summary>
    /// Gets or sets the font size of level 1 headings.
    /// </summary>
    public double H1FontSize
    {
        get => (double)GetValue(H1FontSizeProperty);
        set => SetValue(H1FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of level 2 headings.
    /// </summary>
    public double H2FontSize
    {
        get => (double)GetValue(H2FontSizeProperty);
        set => SetValue(H2FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of level 3 headings.
    /// </summary>
    public double H3FontSize
    {
        get => (double)GetValue(H3FontSizeProperty);
        set => SetValue(H3FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of level 4 headings.
    /// </summary>
    public double H4FontSize
    {
        get => (double)GetValue(H4FontSizeProperty);
        set => SetValue(H4FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of level 5 headings.
    /// </summary>
    public double H5FontSize
    {
        get => (double)GetValue(H5FontSizeProperty);
        set => SetValue(H5FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of level 6 headings.
    /// </summary>
    public double H6FontSize
    {
        get => (double)GetValue(H6FontSizeProperty);
        set => SetValue(H6FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of level 1 headings.
    /// </summary>
    public Brush H1Foreground
    {
        get => GetBrush(H1ForegroundProperty, TextPrimary);
        set => SetValue(H1ForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of level 2 headings.
    /// </summary>
    public Brush H2Foreground
    {
        get => GetBrush(H2ForegroundProperty, TextPrimary);
        set => SetValue(H2ForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of level 3 headings.
    /// </summary>
    public Brush H3Foreground
    {
        get => GetBrush(H3ForegroundProperty, TextPrimary);
        set => SetValue(H3ForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of level 4 headings.
    /// </summary>
    public Brush H4Foreground
    {
        get => GetBrush(H4ForegroundProperty, TextPrimary);
        set => SetValue(H4ForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of level 5 headings.
    /// </summary>
    public Brush H5Foreground
    {
        get => GetBrush(H5ForegroundProperty, TextPrimary);
        set => SetValue(H5ForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of level 6 headings.
    /// </summary>
    public Brush H6Foreground
    {
        get => GetBrush(H6ForegroundProperty, TextPrimary);
        set => SetValue(H6ForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the font weight of level 1 headings.
    /// </summary>
    public FontWeight H1FontWeight
    {
        get => (FontWeight)GetValue(H1FontWeightProperty);
        set => SetValue(H1FontWeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the font weight of level 2 headings.
    /// </summary>
    public FontWeight H2FontWeight
    {
        get => (FontWeight)GetValue(H2FontWeightProperty);
        set => SetValue(H2FontWeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the font weight of level 3 headings.
    /// </summary>
    public FontWeight H3FontWeight
    {
        get => (FontWeight)GetValue(H3FontWeightProperty);
        set => SetValue(H3FontWeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the font weight of level 4 headings.
    /// </summary>
    public FontWeight H4FontWeight
    {
        get => (FontWeight)GetValue(H4FontWeightProperty);
        set => SetValue(H4FontWeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the font weight of level 5 headings.
    /// </summary>
    public FontWeight H5FontWeight
    {
        get => (FontWeight)GetValue(H5FontWeightProperty);
        set => SetValue(H5FontWeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the font weight of level 6 headings.
    /// </summary>
    public FontWeight H6FontWeight
    {
        get => (FontWeight)GetValue(H6FontWeightProperty);
        set => SetValue(H6FontWeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of level 1 headings.
    /// </summary>
    public Thickness H1Margin
    {
        get => (Thickness)GetValue(H1MarginProperty);
        set => SetValue(H1MarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of level 2 headings.
    /// </summary>
    public Thickness H2Margin
    {
        get => (Thickness)GetValue(H2MarginProperty);
        set => SetValue(H2MarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of level 3 headings.
    /// </summary>
    public Thickness H3Margin
    {
        get => (Thickness)GetValue(H3MarginProperty);
        set => SetValue(H3MarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of level 4 headings.
    /// </summary>
    public Thickness H4Margin
    {
        get => (Thickness)GetValue(H4MarginProperty);
        set => SetValue(H4MarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of level 5 headings.
    /// </summary>
    public Thickness H5Margin
    {
        get => (Thickness)GetValue(H5MarginProperty);
        set => SetValue(H5MarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin of level 6 headings.
    /// </summary>
    public Thickness H6Margin
    {
        get => (Thickness)GetValue(H6MarginProperty);
        set => SetValue(H6MarginProperty, value);
    }
}
