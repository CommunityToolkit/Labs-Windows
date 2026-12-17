// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using HtmlAgilityPack;
using Markdig.Syntax.Inlines;
using WinRT;

namespace CommunityToolkit.WinUI.Controls.TextElements;

internal class MyHyperlink : IAddChild
{
    private Hyperlink _hyperlink;
    private LinkInline? _linkInline;
    private HtmlNode? _htmlNode;
    private string? _baseUrl;
    private MarkdownThemes _themes;

    public event TypedEventHandler<Hyperlink, HyperlinkClickEventArgs> ClickEvent
    {
        add
        {
            _hyperlink.Click += value;
        }
        remove
        {
            _hyperlink.Click -= value;
        }
    }

    public bool IsHtml => _htmlNode != null;

    public TextElement TextElement
    {
        get => _hyperlink;
    }

    public MyHyperlink(LinkInline linkInline, string? baseUrl, MarkdownThemes themes)
    {
        _baseUrl = baseUrl;
        _themes = themes;
        var url = linkInline.GetDynamicUrl != null ? linkInline.GetDynamicUrl() ?? linkInline.Url : linkInline.Url;
        _linkInline = linkInline;
        _hyperlink = new Hyperlink()
        {
            NavigateUri = Extensions.GetUri(url, baseUrl),
            Foreground = _themes.LinkForeground
        };
    }

    public MyHyperlink(HtmlNode htmlNode, string? baseUrl, MarkdownThemes themes)
    {
        _baseUrl = baseUrl;
        _themes = themes;
        var url = htmlNode.GetAttribute("href", "#");
        _htmlNode = htmlNode;
        _hyperlink = new Hyperlink()
        {
            NavigateUri = Extensions.GetUri(url, baseUrl),
            Foreground = _themes.LinkForeground
        };
    }

#if !WINAPPSDK
    [DynamicWindowsRuntimeCast(typeof(Windows.UI.Xaml.Documents.Inline))]
#else
    [DynamicWindowsRuntimeCast(typeof(Microsoft.UI.Xaml.Documents.Inline))]
#endif
    public void AddChild(IAddChild child)
    {
        // A hyperlink can't contain UI elements, so inline code in its text is added as a run
        if (child is MyInlineCode inlineCode)
        {
            _hyperlink.Inlines.Add(new Run
            {
                Text = inlineCode.Content,
                FontFamily = _themes.CodeBlockFontFamily,
                FontSize = _themes.InlineCodeFontSize,
                FontWeight = _themes.InlineCodeFontWeight
            });

            return;
        }

#if !WINAPPSDK
        if (child.TextElement is Windows.UI.Xaml.Documents.Inline inlineChild)
        {
            try
            {
                _hyperlink.Inlines.Add(inlineChild);
                // TODO: Add support for click handler
            }
            catch { }
        }
#else
        if (child.TextElement is Microsoft.UI.Xaml.Documents.Inline inlineChild)
        {
            try
            {
                _hyperlink.Inlines.Add(inlineChild);
                // TODO: Add support for click handler
            }
            catch { }
        }
#endif
    }
}
