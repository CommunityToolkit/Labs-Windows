// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using CommunityToolkit.Mvvm.Input;

namespace MarqueeExperiment.Samples;

[ToolkitSample(id: nameof(MarqueeBehaviorSample), "Marquee", description: "A control for scrolling content in a marquee fashion.")]
public sealed partial class MarqueeBehaviorSample : Page
{
    public MarqueeBehaviorSample()
    {
        this.InitializeComponent();
    }

    [RelayCommand]
    private void StartLoop1Marquee() => Loop1Marquee.StartMarquee();

    [RelayCommand]
    private void PauseMarquee() => MarqueeControl.PauseMarquee();

    [RelayCommand]
    private void StartMarquee() => MarqueeControl.StartMarquee();
}
