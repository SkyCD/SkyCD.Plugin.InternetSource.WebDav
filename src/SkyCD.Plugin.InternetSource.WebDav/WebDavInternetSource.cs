using System;
using System.Collections.Generic;
using SkyCD.Plugin.InternetSource.WebDav.Sources;
using SkyCD.SDK.Services;
using SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

namespace SkyCD.Plugin.InternetSource.WebDav;

public sealed partial class WebDavInternetSource : SkyCD.SDK.Capabilities.Sources.ILiveSource, SkyCD.SDK.Capabilities.IHasSecretProperties, IRemoteCatalogFileSession
{
    public WebDavInternetSource(IPluginIconResolver iconResolver, ICatalogService? catalog = null)
    {
        ArgumentNullException.ThrowIfNull(iconResolver);
        this.catalog = catalog;
        Connectors =
        [
            new WebDavCatalogConnector(iconResolver),
            new WebDavCatalogConnector("webdavs", 443, iconResolver),
        ];
    }

    internal IReadOnlyList<WebDavCatalogConnector> Connectors { get; }
}
