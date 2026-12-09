// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Markdig.Syntax.Inlines;
using HtmlAgilityPack;
using System.Globalization;
using Windows.Storage;
using Windows.Storage.Streams;

namespace CommunityToolkit.WinUI.Controls.TextElements;

internal class MyImage : IAddChild
{
    // Shared by all images and created lazily, as a new client for every request is an anti-pattern (it exhausts sockets)
    private static readonly Lazy<HttpClient> SharedHttpClient = new(() => new HttpClient());

    private InlineUIContainer _container = new InlineUIContainer();
    private LinkInline? _linkInline;
    private Image _image = new Image();
    private Uri _uri;
    private HtmlNode? _htmlNode;
    private IImageProvider? _imageProvider;
    private ISVGRenderer _svgRenderer;
    private MarkdownThemes _themes;
    private double _precedentWidth;
    private double _precedentHeight;
    private bool _loaded;

    public TextElement TextElement
    {
        get => _container;
    }

    public MyImage(LinkInline linkInline, Uri uri, MarkdownConfig config)
    {
        _linkInline = linkInline;
        _uri = uri;
        _imageProvider = config.ImageProvider;
        _svgRenderer = config.SVGRenderer == null ? new DefaultSVGRenderer() : config.SVGRenderer;
        _themes = config.Themes;
        Init();
        var size = Extensions.GetMarkdownImageSize(linkInline);
        if (size.Width != 0)
        {
            _precedentWidth = size.Width;
        }
        if (size.Height != 0)
        {
            _precedentHeight = size.Height;
        }
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public MyImage(HtmlNode htmlNode, MarkdownConfig? config)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    {
        _uri = GetImageUri(htmlNode.GetAttribute("src", "#"), config?.BaseUrl);
        _htmlNode = htmlNode;
        _imageProvider = config?.ImageProvider;
        _svgRenderer = config?.SVGRenderer == null ? new DefaultSVGRenderer() : config.SVGRenderer;
        _themes = config?.Themes ?? MarkdownConfig.Default.Themes;
        Init();
        int.TryParse(
            htmlNode.GetAttribute("width", "0"),
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var width
        );
        int.TryParse(
            htmlNode.GetAttribute("height", "0"),
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var height
        );
        if (width > 0)
        {
            _precedentWidth = width;
        }
        if (height > 0)
        {
            _precedentHeight = height;
        }
    }

    private static Uri GetImageUri(string? url, string? baseUrl)
    {
        try
        {
            return Extensions.GetUri(url, baseUrl);
        }
        catch (Exception e) when (e is ArgumentException or UriFormatException)
        {
            // An invalid src (like an empty one) must not break the rendering of the document: the image just fails to load
            return new Uri("about:blank");
        }
    }

    private void Init()
    {
        _image.Loaded += LoadImage;
        _container.Child = _image;
    }

    private async void LoadImage(object sender, RoutedEventArgs e)
    {
        if (_loaded) return;
        try
        {
            // Track whether we have valid natural dimensions to constrain against
            bool hasNaturalWidth = false;
            bool hasNaturalHeight = false;

            if (_imageProvider != null && _imageProvider.ShouldUseThisProvider(_uri.AbsoluteUri))
            {
                _image = await _imageProvider.GetImage(_uri.AbsoluteUri);
                _container.Child = _image;
                
                // Capture natural dimensions as max constraints from the provider image
                // Then clear fixed Width/Height so images can shrink responsively
                if (_image.Width > 0 && !double.IsNaN(_image.Width) && !double.IsInfinity(_image.Width))
                {
                    _image.MaxWidth = _image.Width;
                    _image.Width = double.NaN; // Clear fixed width to allow shrinking
                    hasNaturalWidth = true;
                }
                if (_image.Height > 0 && !double.IsNaN(_image.Height) && !double.IsInfinity(_image.Height))
                {
                    _image.MaxHeight = _image.Height;
                    _image.Height = double.NaN; // Clear fixed height to allow shrinking
                    hasNaturalHeight = true;
                }
                
                _loaded = true;
            }
            else
            {
                (string contentType, IRandomAccessStream stream) = await OpenImageStreamAsync();

                using IRandomAccessStream imageStream = stream;

                if (contentType == "image/svg+xml")
                {
                    string svgString;
                    using (StreamReader reader = new(imageStream.AsStreamForRead(), System.Text.Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
                    {
                        svgString = await reader.ReadToEndAsync();
                    }

                    var resImage = await _svgRenderer.SvgToImage(svgString);
                    if (resImage != null)
                    {
                        _image = resImage;
                        _container.Child = _image;
                    }
                }
                else
                {
                    // Create a BitmapImage for other supported formats
                    BitmapImage bitmap = new BitmapImage();
                    await bitmap.SetSourceAsync(imageStream);
                    _image.Source = bitmap;
                    // Don't set fixed Width/Height - let layout system handle it
                    // Store natural dimensions for MaxWidth/MaxHeight constraints
                    double naturalWidth = bitmap.PixelWidth == 0 ? bitmap.DecodePixelWidth : bitmap.PixelWidth;
                    double naturalHeight = bitmap.PixelHeight == 0 ? bitmap.DecodePixelHeight : bitmap.PixelHeight;

                    // Use natural size as max constraint so image doesn't upscale
                    if (naturalWidth > 0)
                    {
                        _image.MaxWidth = naturalWidth;
                        hasNaturalWidth = true;
                    }
                    if (naturalHeight > 0)
                    {
                        _image.MaxHeight = naturalHeight;
                        hasNaturalHeight = true;
                    }
                }

                _loaded = true;
            }

            // Apply precedent (markdown-specified) dimensions if provided
            // Precedent always takes priority and sets a known dimension
            if (_precedentWidth != 0)
            {
                _image.MaxWidth = _precedentWidth;
                hasNaturalWidth = true;
            }
            if (_precedentHeight != 0)
            {
                _image.MaxHeight = _precedentHeight;
                hasNaturalHeight = true;
            }

            // Apply theme constraints - only if we have a known dimension to constrain
            // This prevents theme constraints from enlarging images with unknown natural size
            if (_themes.ImageMaxWidth > 0 && hasNaturalWidth && _themes.ImageMaxWidth < _image.MaxWidth)
            {
                _image.MaxWidth = _themes.ImageMaxWidth;
            }
            if (_themes.ImageMaxHeight > 0 && hasNaturalHeight && _themes.ImageMaxHeight < _image.MaxHeight)
            {
                _image.MaxHeight = _themes.ImageMaxHeight;
            }
            _image.Stretch = _themes.ImageStretch;
        }
        catch (Exception) { }
    }

    // Opens the image as a seekable stream, which the caller has to dispose. Local files are opened directly,
    // while remote images are copied once into a memory stream (the decoders need to seek, which a network stream can't do).
    private async Task<(string ContentType, IRandomAccessStream Stream)> OpenImageStreamAsync()
    {
        if (_uri.Scheme is "http" or "https")
        {
            using HttpResponseMessage response = await SharedHttpClient.Value.GetAsync(_uri, HttpCompletionOption.ResponseHeadersRead);

            string contentType = response.Content.Headers.ContentType?.MediaType ?? string.Empty;

            InMemoryRandomAccessStream memoryStream = new();

            try
            {
                // The wrapper is not disposed, as that would also dispose the memory stream
                Stream writer = memoryStream.AsStreamForWrite();

                await response.Content.CopyToAsync(writer);
                await writer.FlushAsync();

                memoryStream.Seek(0);
            }
            catch
            {
                memoryStream.Dispose();

                throw;
            }

            return (contentType, memoryStream);
        }

        // Only the files of the app can be loaded. Other URIs (like file paths or UNC shares) could come from untrusted markdown.
        if (_uri.Scheme is not ("ms-appx" or "ms-appdata"))
        {
            throw new NotSupportedException($"The scheme '{_uri.Scheme}' is not supported for images.");
        }

        StorageFile file = await StorageFile.GetFileFromApplicationUriAsync(_uri);

        return (file.FileType.Equals(".svg", StringComparison.OrdinalIgnoreCase) ? "image/svg+xml" : file.ContentType, await file.OpenReadAsync());
    }

    public void AddChild(IAddChild child) {}
}
