using System.Threading.Tasks;
using Avalonia.Controls;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Capabilities.Sources;
using System.Linq;
using Avalonia.Media;
using SkyCD.Plugin.InternetSource.WebDav.Sources;
using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.Plugin.InternetSource.WebDav.Tests;

public sealed class RemoteCatalogProviderTests
{
    [Fact]
    public async Task LiveSourceCreatesSetupWithAutomaticSyncDisabled()
    {
        var source = new WebDavInternetSource(new RecordingIconResolver());
        Assert.Equal(LiveSourceType.InternetSource, Assert.IsAssignableFrom<ILiveSource>(source).Type);
        Assert.Contains("webdavs", source.SupportedFolderTypes);
        using var page = Assert.IsType<PluginConfigurationPage>(await source.GetFormFieldsForCreateAsync(
            "webdavs", "/catalog.skycd", null));
        var setup = Assert.IsType<StackPanel>(page.Content);
        var sync = Assert.Single(setup.Children.OfType<CheckBox>(), option => Equals(option.Content, "Sync automatically"));
        Assert.False(sync.IsChecked);
    }

    [Fact]
    public void ProviderAdvertisesExpectedSchemesWithResolvedIcons()
    {
        var resolver = new RecordingIconResolver();
        var provider = new WebDavInternetSource(resolver);
        var icons = provider.Connectors.Select(connector => connector.Icon).ToArray();
        Assert.All(icons, icon => Assert.Same(resolver.Image, icon));
        Assert.All(provider.Connectors, connector => Assert.IsAssignableFrom<WebDavCatalogConnector>(connector));
        Assert.Equal(["🌐", "🛡️"], resolver.Requests);
        Assert.Equal(["webdav", "webdavs"], provider.Connectors.Select(connector => connector.Scheme));
    }

    [Fact]
    public void SourceRequiresAnIconResolver()
    {
        Assert.Single(typeof(WebDavInternetSource).GetConstructors());
        Assert.Throws<System.ArgumentNullException>(() => new WebDavInternetSource(null!));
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
