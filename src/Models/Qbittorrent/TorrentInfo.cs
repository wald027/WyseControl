using System.Text.Json.Serialization;

namespace WyseControl.Models.Qbittorrent;

public class TorrentInfo
{
    [JsonIgnore]
    public string Hash { get; set; } =
        string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } =
        string.Empty;

    [JsonPropertyName("progress")]
    public double Progress { get; set; }

    [JsonPropertyName("state")]
    public string State { get; set; } =
        string.Empty;

    [JsonPropertyName("dlspeed")]
    public long DownloadSpeedBytesPerSecond { get; set; }

    [JsonPropertyName("eta")]
    public long EtaSeconds { get; set; }
}
