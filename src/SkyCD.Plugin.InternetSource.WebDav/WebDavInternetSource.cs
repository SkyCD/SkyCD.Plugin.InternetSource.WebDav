using System.Collections.Generic;
using System;
using SkyCD.Plugin.InternetSource.WebDav.Sources;
using SkyCD.SDK.Capabilities.Sources;
using SkyCD.SDK.Services;
using SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

namespace SkyCD.Plugin.InternetSource.WebDav;

public sealed class WebDavInternetSource : IRemoteCatalogConnectorProvider, IRemoteConnectionUiCapability
{
    public WebDavInternetSource() : this(IconUnavailable)
    {
    }

    public WebDavInternetSource(IPluginIconResolver iconResolver)
        : this((iconResolver ?? throw new ArgumentNullException(nameof(iconResolver))).ResolveEmoji)
    {
    }

    private WebDavInternetSource(Func<string, object> resolveEmoji)
    {
        Connectors =
        [
            new WebDavCatalogConnector("webdav", 80, handler: null, resolveEmoji: resolveEmoji),
            new WebDavCatalogConnector("webdavs", 443, handler: null, resolveEmoji: resolveEmoji),
        ];
    }

    internal static object IconUnavailable(string emoji) => throw new PluginIconResolutionException(emoji);

    public IReadOnlyList<IRemoteCatalogConnector> Connectors { get; }

    public IReadOnlyCollection<string> Schemes { get; } = ["webdav", "webdavs"];
}
