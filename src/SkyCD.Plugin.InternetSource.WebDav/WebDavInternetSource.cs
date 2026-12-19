using System;
using SkyCD.SDK.Collections;
using System.Collections.Generic;
using SkyCD.Plugin.InternetSource.WebDav.Sources;
using SkyCD.SDK.Services;
using SkyCD.SDK.Localization;
using SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

namespace SkyCD.Plugin.InternetSource.WebDav;

public sealed partial class WebDavInternetSource : SkyCD.SDK.Capabilities.Sources.ILiveSource, SkyCD.SDK.Capabilities.IHasSecretProperties, IRemoteCatalogFileSession
{
    private readonly ITranslationService? translations;

    public WebDavInternetSource(IPluginIconResolver iconResolver, ICatalogCollection? catalog = null,
        ITranslationService? translations = null)
    {
        ArgumentNullException.ThrowIfNull(iconResolver);
        this.catalog = catalog;
        this.translations = translations;
        translations?.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(WebDavInternetSource).Assembly,
            "SkyCD.Plugin.InternetSource.WebDav.Translations."));
        Connectors =
        [
            new WebDavCatalogConnector(iconResolver),
            new WebDavCatalogConnector("webdavs", 443, iconResolver),
        ];
    }

    internal IReadOnlyList<WebDavCatalogConnector> Connectors { get; }
}
