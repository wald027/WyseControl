using System.Text.Json.Serialization;

namespace WyseControl.Models.Qbittorrent;

public class MainDataResponse
{
    [JsonPropertyName("server_state")]
    public ServerState ServerState { get; set; } =
        new();

    [JsonPropertyName("torrents")]
    public Dictionary<string, TorrentInfo> Torrents { get; set; } =
        new();
}
