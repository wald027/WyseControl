using WyseControl.Models;

namespace WyseControl.Services;

public interface IQbittorrentService
{
    Task<DownloadStatus> GetStatusAsync();

    Task<IReadOnlyList<DownloadItem>> GetDownloadsAsync();

    Task StartAsync();

    Task StopAsync();

    Task PauseAsync(
        string hash);

    Task ResumeAsync(
        string hash);

    Task DeleteAsync(
        string hash);
}
