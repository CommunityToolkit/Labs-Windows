// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace MarqueeExperiment.Samples;

[ToolkitSample(id: nameof(MarqueeEventsSample), "Marquee", description: "A control for scrolling content in a marquee fashion.")]
public sealed partial class MarqueeEventsSample : Page
{
    public MarqueeEventsSample()
    {
        this.InitializeComponent();
    }

    private void Loop1Marquee_PointerEntered(object sender, PointerRoutedEventArgs e) => Loop1Marquee.StartMarquee();

    private void MarqueeControl_PointerEntered(object sender, PointerRoutedEventArgs e) => MarqueeControl.PauseMarquee();

    private void MarqueeControl_PointerExited(object sender, PointerRoutedEventArgs e) => MarqueeControl.StartMarquee();
}
