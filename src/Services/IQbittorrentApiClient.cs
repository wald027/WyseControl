using WyseControl.Models.Qbittorrent;

namespace WyseControl.Services;

public interface IQbittorrentApiClient
{
    Task<MainDataResponse> GetMainDataAsync();

    Task PauseAsync(
        string hash);

    Task ResumeAsync(
        string hash);

    Task DeleteAsync(
        string hash);
}
