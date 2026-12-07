using System.Collections.Generic;
using SkyCD.Plugin.InternetSource.WebDav.Sources;
using SkyCD.SDK.Capabilities.Sources;
using SkyCD.SDK.Services;
using SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

namespace SkyCD.Plugin.InternetSource.WebDav;

public sealed class WebDavInternetSource : IRemoteCatalogConnectorProvider, IRemoteConnectionUiCapability
{
    public WebDavInternetSource() : this(null)
    {
    }

    public WebDavInternetSource(IPluginIconResolver? iconResolver)
    {
        Connectors =
        [
            new WebDavCatalogConnector("webdav", 80) { IconResolver = iconResolver },
            new WebDavCatalogConnector("webdavs", 443) { IconResolver = iconResolver },
        ];
    }

    public IReadOnlyList<IRemoteCatalogConnector> Connectors { get; }

    public IReadOnlyCollection<string> Schemes { get; } = ["webdav", "webdavs"];
}
