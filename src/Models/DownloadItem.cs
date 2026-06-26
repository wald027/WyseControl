namespace WyseControl.Models;

public class DownloadItem
{
    public string Name { get; set; } =
        string.Empty;

    public double Progress { get; set; }

    public string State { get; set; } =
        string.Empty;

    public string DownloadSpeed { get; set; } =
        "0 KB/s";

    public string Eta { get; set; } =
        "-";

    public string Hash { get; set; } =
        string.Empty;
}
