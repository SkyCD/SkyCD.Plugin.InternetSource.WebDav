using System;
using System.Collections.Generic;
using SkyCD.Plugin.InternetSource.WebDav.Sources;
using SkyCD.SDK.Capabilities.Sources;
using SkyCD.SDK.Capabilities.Sources.RemoteCatalog;
using SkyCD.SDK.Services;

namespace SkyCD.Plugin.InternetSource.WebDav;

public sealed class WebDavInternetSource : IRemoteCatalogConnectorProvider, IRemoteConnectionUiCapability
{
    public WebDavInternetSource(IPluginIconResolver iconResolver)
    {
        ArgumentNullException.ThrowIfNull(iconResolver);
        Connectors =
        [
            new WebDavCatalogConnector("webdav", 80, iconResolver),
            new WebDavCatalogConnector("webdavs", 443, iconResolver),
        ];
    }

    public IReadOnlyList<IRemoteCatalogConnector> Connectors { get; }

    public IReadOnlyCollection<string> Schemes { get; } = ["webdav", "webdavs"];
}
