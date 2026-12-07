using System.Linq;
using Avalonia.Media;
using SkyCD.SDK.Services;
using SkyCD.Plugin.Runtime.Factories;
using SkyCD.Plugin.InternetSource.WebDav.Sources;
using SkyCD.Presentation.Scanning;
using SkyCD.SDK.Capabilities.Sources;
using SkyCD.SDK.Capabilities.Sources.RemoteCatalog;
using Xunit;

namespace SkyCD.Plugin.InternetSource.WebDav.Tests;

public sealed class RemoteCatalogProviderTests
{
    [Theory]
    [InlineData("webdav://example.com/pub", "webdav", 80, "/pub")]
    [InlineData("webdavs://example.com/pub", "webdavs", 443, "/pub")]
    [InlineData("webdav://example.com:8080/a%20b/", "webdav", 8080, "/a b")]
    public void Parse_WebDavSchemesAndNormalizesPath(string address, string scheme, int port, string path)
    {
        var location = RemoteLocationParser.Parse(address);
        Assert.Equal(scheme, location.Scheme);
        Assert.Equal(port, location.Port);
        Assert.Equal(path, location.Path);
    }

    [Fact]
    public void Registry_WebDavSchemes_ResolveToTheWebDavConnector()
    {
        Assert.IsType<WebDavCatalogConnector>(RemoteCatalogProviderRegistry.Default.Get("webdav"));
        Assert.IsType<WebDavCatalogConnector>(RemoteCatalogProviderRegistry.Default.Get("webdavs"));

        // Plain HTTP(S) stays unclaimed so ordinary web pages cannot masquerade as sources.
        Assert.Throws<RemoteSchemeNotSupportedException>(() => RemoteCatalogProviderRegistry.Default.Get("http"));
        Assert.Throws<RemoteSchemeNotSupportedException>(() => RemoteCatalogProviderRegistry.Default.Get("https"));
    }

    [Fact]
    public void PluginDiscoveryAdvertisesExpectedSchemes()
    {
        var plugin = new DiscoveredPluginFactory().BuildFromAssembly(typeof(WebDavInternetSource).Assembly);
        Assert.Equal("SkyCD.Plugin.InternetSource.WebDav", plugin.Id);
        var provider = Assert.Single(plugin.Capabilities.OfType<IRemoteCatalogConnectorProvider>());
        var resolver = new RecordingIconResolver();
        var icons = new WebDavInternetSource(resolver).Connectors.Select(connector => connector.Icon).ToArray();
        Assert.All(icons, icon => Assert.Same(resolver.Image, icon));
        Assert.Equal(["🌐", "🛡️"], resolver.Requests);
        Assert.Equal(["webdav", "webdavs"], provider.Connectors.Select(connector => connector.Scheme));
    }
    private sealed class RecordingIconResolver : IPluginIconResolver
    {
        public DrawingImage Image { get; } = new();

        public System.Collections.Generic.List<string> Requests { get; } = [];

        public object ResolveEmoji(string emoji)
        {
            Requests.Add(emoji);
            return Image;
        }

        public object ResolveImage(byte[] encodedImage) => throw new System.NotSupportedException();
    }

}
