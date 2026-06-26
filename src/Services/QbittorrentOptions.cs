namespace WyseControl.Services;

public class QbittorrentOptions
{
    public string BaseUrl { get; set; } =
        "http://localhost:8080";

    public string Username { get; set; } =
        string.Empty;

    public string Password { get; set; } =
        string.Empty;
}
