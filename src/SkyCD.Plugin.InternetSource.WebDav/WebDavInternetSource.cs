using System;
using SkyCD.SDK.Database.Catalog;
using System.Collections.Generic;
using SkyCD.Plugin.InternetSource.WebDav.Sources;
using SkyCD.SDK.Localization;
using SkyCD.SDK.UI;

namespace SkyCD.Plugin.InternetSource.WebDav;

public sealed partial class WebDavInternetSource : SkyCD.SDK.Sources.Live.IInternetSourceCapability, SkyCD.SDK.Database.Catalog.Properties.Security.IHasSecretProperties, IDisposable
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
