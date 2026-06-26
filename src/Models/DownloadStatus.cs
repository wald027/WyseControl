namespace WyseControl.Models;

public class DownloadStatus
{
    public bool Running { get; set; }

    public int ActiveDownloads { get; set; }

    public string State { get; set; } =
        "Unavailable";

    public string DownloadSpeed { get; set; } =
        "0 KB/s";

    public string UploadSpeed { get; set; } =
        "0 KB/s";
}
