using SkyCD.SDK.Capabilities.Sources.RemoteCatalog;
using System.Threading.Tasks;
using Avalonia.Controls;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Capabilities.Sources;
using System.Linq;
using System.Collections.Generic;
using Avalonia.Media;
using SkyCD.Plugin.InternetSource.WebDav.Sources;
using SkyCD.SDK.Services;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.Plugin.InternetSource.WebDav.Tests;

public sealed class RemoteCatalogProviderTests
{
    [Fact]
    public void SetupSavesConnectionFieldsAndDeclaresCredentialsSecret()
    {
        var source = new WebDavInternetSource(new RecordingIconResolver());
        var location = new RemoteLocation("webdavs", "example.com", 443, "/share", "webdavs://example.com/share");
        var settings = WebDavInternetSource.CreateSettings(location, new RemoteCredentials("alice", "secret", false), syncEnabled: true);
        Assert.Equal("webdavs", settings["connectionType"]);
        Assert.Equal("example.com", settings["host"]);
        Assert.Equal("443", settings["port"]);
        Assert.Equal("/share", settings["path"]);
        Assert.Equal("alice", settings["username"]);
        Assert.Equal("secret", settings["password"]);
        Assert.Contains("skycd.live_source_configuration.username", source.SecretPropertiesNames);
        Assert.Contains("skycd.live_source_configuration.password", source.SecretPropertiesNames);
    }

    [Fact]
    public async Task LiveSourceCreatesSetupWithAutomaticSyncDisabled()
    {
        var source = new WebDavInternetSource(new RecordingIconResolver());
        Assert.Equal(LiveSourceType.InternetSource, Assert.IsAssignableFrom<ILiveSource>(source).Type);
        Assert.Contains("webdavs", source.SupportedFolderTypes);
        using var page = Assert.IsAssignableFrom<ILiveSourceConfigurationArea>(await source.CreateConfigurationAreaAsync(
            "webdavs", "/catalog.skycd", null, null));
        var setup = Assert.IsAssignableFrom<StackPanel>(page.Content);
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

    [Fact]
    public async Task InvalidServerUsesTheRegisteredPluginCatalog()
    {
        var translations = new LithuanianTranslations();
        var provider = new WebDavInternetSource(new RecordingIconResolver(),
            translations: translations);
        using var page = Assert.IsAssignableFrom<ILiveSourceConfigurationArea>(await provider.CreateConfigurationAreaAsync(
            "webdav", null, null, null));

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(translations.Catalog);
        Assert.Contains("Enter a valid server host and port.", catalog.GetCatalog("en"));
        Assert.Contains(LithuanianTranslations.InvalidServer, catalog.GetCatalog("lt"));
        Assert.False(await page.ValidateAsync());
        var host = Assert.IsAssignableFrom<StackPanel>(page.Content).Children.OfType<TextBox>().First();
        Assert.Contains(LithuanianTranslations.InvalidServer, DataValidationErrors.GetErrors(host)!);
    }

    private sealed class LithuanianTranslations : ITranslationService
    {
        public EmbeddedTranslationCatalog? Catalog { get; private set; }

        public void RegisterCatalog(EmbeddedTranslationCatalog catalog) => Catalog = catalog;

        public System.Collections.Generic.IReadOnlyList<SkyCD.SDK.Capabilities.AutoTranslation.ConfiguredAutomaticTranslator>
            ConfiguredAutomaticTranslators => [];

        public System.Threading.Tasks.Task<string> DoAutomaticTranslatationAsync(string serviceId, string text,
            string? langFrom, string langTo, System.Threading.CancellationToken cancellationToken = default)
            => throw new System.NotSupportedException();

        internal const string InvalidServer = "Įveskite tinkamą serverio adresą ir prievadą.";

        public IReadOnlyDictionary<string, string> GetTranslations() => new Dictionary<string, string>();

        public string Format(string key, params object[] arguments) =>
            key == "errors.invalid_server" ? InvalidServer : key;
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
