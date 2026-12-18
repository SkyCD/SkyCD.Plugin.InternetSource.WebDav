using SkyCD.SDK.Capabilities.Sources;

namespace SkyCD.Plugin.InternetSource.WebDav.Configuration;

internal sealed class WebDavSourceConfiguration : ILiveSourceConfigurationModel
{
    public bool IsEnabled { get; init; } = true;

    public string? Connection { get; init; }

    public bool InitialListingComplete { get; init; }
}
