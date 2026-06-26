using System.Text.Json.Serialization;

namespace WyseControl.Models.Qbittorrent;

public class ServerState
{
    [JsonPropertyName("connection_status")]
    public string ConnectionStatus { get; set; } =
        string.Empty;

    [JsonPropertyName("dl_info_speed")]
    public long DownloadSpeedBytesPerSecond { get; set; }

    [JsonPropertyName("up_info_speed")]
    public long UploadSpeedBytesPerSecond { get; set; }
}
