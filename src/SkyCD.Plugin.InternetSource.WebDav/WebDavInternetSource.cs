using System;
using System.Collections.Generic;
using SkyCD.Plugin.InternetSource.WebDav.Sources;
using SkyCD.SDK.Capabilities.Sources.RemoteCatalog;
using SkyCD.SDK.Services;

namespace SkyCD.Plugin.InternetSource.WebDav;

public sealed partial class WebDavInternetSource : IRemoteCatalogConnectorProvider, SkyCD.SDK.Capabilities.Sources.ILiveSource, SkyCD.SDK.Capabilities.IHasSecretProperties
{
    public WebDavInternetSource(IPluginIconResolver iconResolver, ICatalogService? catalog = null)
    {
        ArgumentNullException.ThrowIfNull(iconResolver);
        this.catalog = catalog;
        Connectors =
        [
            new WebDavCatalogConnector("webdav", 80, iconResolver),
            new WebDavCatalogConnector("webdavs", 443, iconResolver),
        ];
    }

    public IReadOnlyList<IRemoteCatalogConnector> Connectors { get; }
}
