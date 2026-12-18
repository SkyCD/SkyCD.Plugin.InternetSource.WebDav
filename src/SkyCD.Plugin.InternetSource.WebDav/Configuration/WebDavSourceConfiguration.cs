using System.Text.Json.Serialization;
using SkyCD.SDK.Capabilities.Sources;

namespace SkyCD.Plugin.InternetSource.WebDav.Configuration;

internal sealed class WebDavSourceConfiguration : ILiveSourceConfigurationModel
{
    [JsonPropertyName(LiveSourceConfiguration.IsEnabledProperty)]
    public bool IsEnabled { get; init; } = true;

    [JsonPropertyName("skycd.remote_connection")]
    public string? Connection { get; init; }

    [JsonPropertyName("skycd.remote_initial_listing_complete")]
    public bool InitialListingComplete { get; init; }

}
