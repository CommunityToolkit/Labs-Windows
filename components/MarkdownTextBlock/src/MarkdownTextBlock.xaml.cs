// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using CommunityToolkit.WinUI.Controls.Renderers;
using CommunityToolkit.WinUI.Controls.Renderers.ObjectRenderers;
using CommunityToolkit.WinUI.Controls.Renderers.ObjectRenderers.Extensions;
using CommunityToolkit.WinUI.Controls.Renderers.ObjectRenderers.Inlines;
using CommunityToolkit.WinUI.Controls.TextElements;
using Markdig;
using Markdig.Syntax;
using WinRT;
#if WINAPPSDK
using Microsoft.UI.Dispatching;
#else
using Windows.System;
#endif

namespace CommunityToolkit.WinUI.Controls;

[TemplatePart(Name = MarkdownContainerName, Type = typeof(Grid))]
public partial class MarkdownTextBlock : Control
{
    private const string MarkdownContainerName = "MarkdownContainer";

    // Holds the themes of the config, so that the theme resources set on them are updated by the framework
    // when the theme of the control changes. They wouldn't be otherwise, as the config is not a DependencyObject.
    private const string ObservedThemesKey = "__MarkdownThemes";

    private readonly DispatcherQueue? _dispatcherQueue;
    private readonly Dictionary<string, Border> _defaultBrushProbes = [];
    private Grid? _container;
    private MarkdownPipeline _pipeline = null!;
    private MyFlowDocument _document;
    private WinUIRenderer? _renderer;
    private MarkdownConfig? _defaultConfig;
    private MarkdownThemes? _observedThemes;
    private MarkdownThemes? _attachedThemes;
    private int _renderedThemesVersion;
    private ElementTheme _renderedTheme;
    private bool _isRenderUpdatePending;

    /// <summary>
    /// Raised when a link in the markdown is clicked.
    /// </summary>
    public event EventHandler<LinkClickedEventArgs>? OnLinkClicked;

    /// <summary>
    /// Initializes a new instance of the <see cref="MarkdownTextBlock"/> class.
    /// </summary>
    public MarkdownTextBlock()
    {
        this.DefaultStyleKey = typeof(MarkdownTextBlock);
        _document = new MyFlowDocument();
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();

        Loaded += MarkdownTextBlock_Loaded;
        Unloaded += MarkdownTextBlock_Unloaded;
        ActualThemeChanged += MarkdownTextBlock_ActualThemeChanged;
    }

    [DynamicWindowsRuntimeCast(typeof(Grid))]
    [DynamicWindowsRuntimeCast(typeof(Border))]
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        var pipelineBuilder = new MarkdownPipelineBuilder();

        // NOTE: Order matters here
        if (UseEmphasisExtras) pipelineBuilder = pipelineBuilder.UseEmphasisExtras();
        if (UsePipeTables) pipelineBuilder = pipelineBuilder.UsePipeTables();
        if (UseListExtras) pipelineBuilder = pipelineBuilder.UseListExtras();
        if (UseTaskLists) pipelineBuilder = pipelineBuilder.UseTaskLists();
        if (UseAutoLinks) pipelineBuilder = pipelineBuilder.UseAutoLinks();
        if (UseSoftlineBreakAsHardlineBreak) pipelineBuilder = pipelineBuilder.UseSoftlineBreakAsHardlineBreak();
        if (DisableHtml) pipelineBuilder = pipelineBuilder.DisableHtml();

        _pipeline = pipelineBuilder.Build();

        _container = (Grid)GetTemplateChild(MarkdownContainerName);

        // The container also has the probes of the default brushes, so it can't be cleared
        if (!_container.Children.Contains(_document.RichTextBlock))
        {
            _container.Children.Add(_document.RichTextBlock);
        }

        _defaultBrushProbes.Clear();

        foreach (string key in MarkdownThemes.DefaultBrushKeys)
        {
            if (GetTemplateChild(key + "Probe") is Border probe)
            {
                _defaultBrushProbes[key] = probe;
            }
        }

        // The default brushes change with the theme of the control, or with high contrast
        if (_defaultBrushProbes.Count > 0)
        {
            _defaultBrushProbes[MarkdownThemes.DefaultBrushKeys[0]].RegisterPropertyChangedCallback(Border.BackgroundProperty, DefaultBrushes_Changed);
        }

        Build();
    }

    internal bool RaiseLinkClickedEvent(Uri uri)
    {
        if (OnLinkClicked == null)
        {
            return false;
        }
        var args = new LinkClickedEventArgs(uri);
        OnLinkClicked?.Invoke(this, args);
        return args.Handled;
    }

    private static void OnConfigChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is MarkdownTextBlock self)
        {
            self.UpdateThemes();
            self.ApplyConfig(self.Config);
        }
    }

    private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is MarkdownTextBlock self && e.NewValue != null)
        {
            self.ApplyText(true);
        }
    }

    /// <summary>
    /// Renders the document again when the default brushes of the template change.
    /// </summary>
    private void DefaultBrushes_Changed(DependencyObject sender, DependencyProperty dp)
    {
        InvalidateRendering();
    }

    /// <summary>
    /// Applies a new config to the renderer and renders the document again.
    /// </summary>
    private void ApplyConfig(MarkdownConfig config)
    {
        if (_renderer != null)
        {
            _renderer.Config = config;
            InvalidateRendering();
        }
    }

    private void ApplyText(bool rerender)
    {
        // The document is rendered now, so a pending update would just render it again
        _isRenderUpdatePending = false;

        if (_renderer != null)
        {
            if (rerender)
            {
                _renderer.ReloadDocument();
            }

            if (!string.IsNullOrEmpty(Text))
            {
                var parsedMarkdown = Markdown.Parse(Text, _pipeline);
                this.MarkdownDocument = parsedMarkdown;
                RenderDocument(parsedMarkdown);
            }
        }
    }

    /// <summary>
    /// Renders a parsed document, using the default brushes of the themes that follow the theme of the control.
    /// </summary>
    private void RenderDocument(MarkdownDocument document)
    {
        // The default brushes of the themes are in the template, so that they follow the theme of the control
        MarkdownThemes themes = _renderer!.Config.Themes;

        // The themes of the config could have been replaced
        if (IsLoaded && !ReferenceEquals(themes, _observedThemes))
        {
            UpdateThemes();
        }

        themes.DefaultBrushProvider = GetDefaultBrush;
        _renderedThemesVersion = themes.Version;
        _renderedTheme = ActualTheme;

        try
        {
            _renderer.Render(document);
        }
        finally
        {
            // Themes can be shared, so they shouldn't keep the control alive
            themes.DefaultBrushProvider = null;
        }
    }

    /// <summary>
    /// Gets the default brush for a theme resource key from the probe elements of the template.
    /// </summary>
    private Brush? GetDefaultBrush(string key)
    {
        return _defaultBrushProbes.TryGetValue(key, out Border? probe) ? probe.Background : null;
    }

    /// <summary>
    /// Renders the document that was already parsed again, to apply changes to the themes or the config.
    /// </summary>
    private void ReapplyTheme()
    {
        if (!_isRenderUpdatePending)
        {
            return;
        }

        _isRenderUpdatePending = false;

        if (_renderer != null)
        {
            _renderer.ReloadDocument();

            if (MarkdownDocument is MarkdownDocument document && !string.IsNullOrEmpty(Text))
            {
                RenderDocument(document);
            }
        }
    }

    /// <summary>
    /// Schedules a single rendering update, coalescing the changes that happen at once.
    /// </summary>
    private void InvalidateRendering()
    {
        if (_isRenderUpdatePending || _dispatcherQueue is null)
        {
            return;
        }

        _isRenderUpdatePending = _dispatcherQueue.TryEnqueue(ReapplyTheme);
    }

    /// <summary>
    /// Synchronizes the event subscriptions and the ownership of the themes with the current config and load state.
    /// </summary>
    private void UpdateThemes()
    {
        MarkdownThemes themes = Config.Themes;

        // The events are only subscribed while the control is loaded, so that the themes (which can be shared) don't keep it alive
        MarkdownThemes? observedThemes = IsLoaded ? themes : null;

        if (!ReferenceEquals(observedThemes, _observedThemes))
        {
            if (_observedThemes is not null)
            {
                _observedThemes.Changed -= MarkdownThemes_Changed;
                _observedThemes.OwnerReleased -= MarkdownThemes_OwnerReleased;
            }

            _observedThemes = observedThemes;

            if (observedThemes is not null)
            {
                observedThemes.Changed += MarkdownThemes_Changed;
                observedThemes.OwnerReleased += MarkdownThemes_OwnerReleased;
            }
        }

        // The resources could have been replaced after the themes were attached
        if (_attachedThemes is not null && !(Resources.TryGetValue(ObservedThemesKey, out object? attached) && ReferenceEquals(attached, _attachedThemes)))
        {
            _attachedThemes = null;
        }

        if (!ReferenceEquals(themes, _attachedThemes))
        {
            MarkdownThemes? previous = _attachedThemes;
            _attachedThemes = null;

            if (previous is not null)
            {
                Resources.Remove(ObservedThemesKey);
                previous.ReleaseOwner();
            }
        }

        if (_attachedThemes is null)
        {
            TryAttachThemes(themes);
        }
    }

    /// <summary>
    /// Puts the themes in the resources of the control, so that their theme resources are updated with its theme.
    /// </summary>
    private void TryAttachThemes(MarkdownThemes themes)
    {
        // The themes are attached as soon as they are set, so that they get the theme of the control when it enters the tree.
        // A themes object can only be in the resources of one element, so when it's shared the first control that uses it owns it,
        // unless it's not loaded and another control that is loaded needs the themes.
        if (themes.Owner is { } ownerReference && ownerReference.TryGetTarget(out MarkdownTextBlock? owner) && !ReferenceEquals(owner, this))
        {
            if (!IsLoaded || owner.IsLoaded)
            {
                return;
            }

            owner.DetachThemes(themes);
        }

        try
        {
            Resources[ObservedThemesKey] = themes;
        }
        catch (Exception)
        {
            // The themes are already in the resources of another element (for instance of a page), which updates them with its theme
            return;
        }

        themes.Owner = new WeakReference<MarkdownTextBlock>(this);
        _attachedThemes = themes;
    }

    /// <summary>
    /// Removes the themes from the resources of the control and releases their ownership.
    /// </summary>
    private void DetachThemes(MarkdownThemes themes)
    {
        if (ReferenceEquals(_attachedThemes, themes))
        {
            _attachedThemes = null;
            Resources.Remove(ObservedThemesKey);
        }

        themes.Owner = null;
    }

    /// <summary>
    /// Renders the document again when a property of the themes changes.
    /// </summary>
    private void MarkdownThemes_Changed(object? sender, EventArgs e)
    {
        InvalidateRendering();
    }

    /// <summary>
    /// Tries to take over the themes when their owner stops using them.
    /// </summary>
    private void MarkdownThemes_OwnerReleased(object? sender, EventArgs e)
    {
        UpdateThemes();
    }

    /// <summary>
    /// Subscribes to the themes and renders the document again if they or the theme of the control changed while unloaded.
    /// </summary>
    private void MarkdownTextBlock_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateThemes();

        // The themes could have changed while the control wasn't loaded, and its theme is only known once it's in the tree
        if (_renderer != null && Config.Themes is MarkdownThemes themes && (themes.Version != _renderedThemesVersion || _renderedTheme != ActualTheme))
        {
            InvalidateRendering();
        }
    }

    /// <summary>
    /// Unsubscribes from the themes and lets other loaded controls take them over.
    /// </summary>
    private void MarkdownTextBlock_Unloaded(object sender, RoutedEventArgs e)
    {
        UpdateThemes();

        // The loaded controls that share the themes can take them over, as this control doesn't get the theme updates anymore
        if (!IsLoaded && _attachedThemes is { } themes)
        {
            themes.NotifyOwnerUnloaded();
        }
    }

    /// <summary>
    /// Renders the document again when the theme of the control changes.
    /// </summary>
    private void MarkdownTextBlock_ActualThemeChanged(FrameworkElement sender, object args)
    {
        // The default brushes of the themes have been updated with the theme
        InvalidateRendering();
    }

    private void Build()
    {
        if (Config != null)
        {
            if (_renderer == null)
            {
                _renderer = new WinUIRenderer(_document, Config, this);

                // Default block renderers
                _renderer.ObjectRenderers.Add(new CodeBlockRenderer());
                _renderer.ObjectRenderers.Add(new ListRenderer());
                _renderer.ObjectRenderers.Add(new ListItemRenderer());
                _renderer.ObjectRenderers.Add(new HeadingRenderer());
                _renderer.ObjectRenderers.Add(new ParagraphRenderer());
                _renderer.ObjectRenderers.Add(new QuoteBlockRenderer());
                _renderer.ObjectRenderers.Add(new ThematicBreakRenderer());
                if (!DisableHtml) _renderer.ObjectRenderers.Add(new HtmlBlockRenderer());

                // Default inline renderers
                if (UseAutoLinks) _renderer.ObjectRenderers.Add(new AutoLinkInlineRenderer());
                _renderer.ObjectRenderers.Add(new CodeInlineRenderer());
                _renderer.ObjectRenderers.Add(new DelimiterInlineRenderer());
                _renderer.ObjectRenderers.Add(new EmphasisInlineRenderer());
                if (!DisableHtml) _renderer.ObjectRenderers.Add(new HtmlEntityInlineRenderer());
                _renderer.ObjectRenderers.Add(new LineBreakInlineRenderer());
                if (!DisableLinks) _renderer.ObjectRenderers.Add(new LinkInlineRenderer());
                _renderer.ObjectRenderers.Add(new LiteralInlineRenderer());
                if (!DisableLinks) _renderer.ObjectRenderers.Add(new ContainerInlineRenderer());

                // Extension renderers
                if (UsePipeTables) _renderer.ObjectRenderers.Add(new TableRenderer());
                if (UseTaskLists) _renderer.ObjectRenderers.Add(new TaskListRenderer());
                if (!DisableHtml) _renderer.ObjectRenderers.Add(new HtmlInlineRenderer());
            }
            _pipeline.Setup(_renderer);
            ApplyText(false);
        }
    }
}
