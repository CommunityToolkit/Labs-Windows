// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

#if !WINAPPSDK
 // WASM on WinUI2 needs SkiaSharp.Views.UWP too.
using SkiaSharp.Views.UWP;
#else
using SkiaSharp.Views.Windows;
#endif

namespace CommunityToolkit.WinUI.Rive;

// This file contains platform-specific customizations of RivePlayer.
[TemplatePart(Name = SkiaSurfacePartName, Type = typeof(ContentPresenter))]
public partial class RivePlayer : Control
{
    private const string SkiaSurfacePartName = "SkiaSurface";
    ContentPresenter? _skiaSurface;
    private bool _drawInBackground;

    /// <summary>
    /// Controls whether the RivePlayer should run its rendering and animation logic in a background
    /// thread. This cannot be modified after the control has finished loading.
    /// </summary>
    public bool DrawInBackground
    {
        get => _drawInBackground;
        set
        {
            if (_skiaSurface != null)
            {
                throw new InvalidOperationException(
                    "RivePlayer.DrawInBackground cannot be modified after the control has finished loading.");
            }
            _drawInBackground = value;
        }
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate()
    {
        _skiaSurface = GetTemplateChild(SkiaSurfacePartName) as ContentPresenter;
        if (_skiaSurface != null && _skiaSurface.Content == null)
        {
            // SKSwapChainPanel isn't available on WinAppSdk, and doesn't work in WASM yet.
            var xamlCanvas = new SKXamlCanvas();
            xamlCanvas.PaintSurface += OnPaintSurface;
            _skiaSurface.Content = xamlCanvas;
        }
        base.OnApplyTemplate();
    }

    /// <summary>
    /// Schedules a repaint and a call to <see cref="PaintNextAnimationFrame"/>. Overlapping calls
    /// between frame boundaries are coalesced.
    /// </summary>
    internal void InvalidateAnimation()
    {
        var xamlCanvas = _skiaSurface?.Content as SKXamlCanvas;
        xamlCanvas?.Invalidate();
    }

    private void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e)
    {
        this.PaintNextAnimationFrame(e.Surface, e.Info.Width, e.Info.Height);
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
#if HAS_UNO
        // XamlRoot.IsHostVisible isn't implemented in Uno.
        OnXamlRootChanged(isHostVisible:true);
#else
        this.XamlRoot.Changed += (XamlRoot xamlRoot, XamlRootChangedEventArgs a) =>
        {
            OnXamlRootChanged(xamlRoot.IsHostVisible);
        };
        OnXamlRootChanged(this.XamlRoot.IsHostVisible);
#endif
    }
}
