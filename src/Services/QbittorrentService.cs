using WyseControl.Models;
using WyseControl.Models.Qbittorrent;

namespace WyseControl.Services;

public class QbittorrentService : IQbittorrentService
{
    private readonly IQbittorrentApiClient _apiClient;

    public QbittorrentService(
        IQbittorrentApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<DownloadStatus> GetStatusAsync()
    {
        try
        {
            var mainData =
                await _apiClient.GetMainDataAsync();

            var downloadingTorrents =
                GetDownloadingTorrents(
                    mainData.Torrents.Values)
                    .ToArray();

            var managedTorrents =
                GetManagedTorrents(
                    mainData.Torrents.Values)
                    .ToArray();

            return new DownloadStatus
            {
                Running = true,
                ActiveDownloads = managedTorrents.Length,
                State = GetState(
                    mainData.ServerState,
                    downloadingTorrents.Length,
                    managedTorrents.Length),
                DownloadSpeed = FormatSpeed(
                    mainData.ServerState.DownloadSpeedBytesPerSecond),
                UploadSpeed = FormatSpeed(
                    mainData.ServerState.UploadSpeedBytesPerSecond)
            };
        }
        catch
        {
            return new DownloadStatus
            {
                Running = false,
                ActiveDownloads = 0,
                State = "Unavailable",
                DownloadSpeed = "0 KB/s",
                UploadSpeed = "0 KB/s"
            };
        }
    }

    public async Task<IReadOnlyList<DownloadItem>> GetDownloadsAsync()
    {
        var mainData =
            await _apiClient.GetMainDataAsync();

        return mainData.Torrents.Values
            .OrderByDescending(
                torrent => torrent.DownloadSpeedBytesPerSecond)
            .ThenBy(
                torrent => torrent.Name)
            .Select(ToDownloadItem)
            .ToArray();
    }

    public async Task StartAsync()
    {
        await _apiClient.ResumeAsync(
            "all");
    }

    public async Task StopAsync()
    {
        await _apiClient.PauseAsync(
            "all");
    }

    public async Task PauseAsync(
        string hash)
    {
        await _apiClient.PauseAsync(
            hash);
    }

    public async Task ResumeAsync(
        string hash)
    {
        await _apiClient.ResumeAsync(
            hash);
    }

    public async Task DeleteAsync(
        string hash)
    {
        await _apiClient.DeleteAsync(
            hash);
    }

    private static IEnumerable<TorrentInfo> GetDownloadingTorrents(
        IEnumerable<TorrentInfo> torrents)
    {
        return torrents.Where(
            torrent => IsDownloadingState(
                torrent.State));
    }

    private static IEnumerable<TorrentInfo> GetManagedTorrents(
        IEnumerable<TorrentInfo> torrents)
    {
        return torrents.Where(
            torrent => IsDownloadingState(
                    torrent.State)
                || IsSeedingState(
                    torrent.State));
    }

    private static DownloadItem ToDownloadItem(
        TorrentInfo torrent)
    {
        return new DownloadItem
        {
            Name = torrent.Name,
            Progress = Math.Round(
                torrent.Progress,
                4),
            State = torrent.State,
            DownloadSpeed = FormatSpeed(
                torrent.DownloadSpeedBytesPerSecond),
            Eta = FormatEta(
                torrent.EtaSeconds),
            Hash = torrent.Hash
        };
    }

    private static string GetState(
        ServerState serverState,
        int downloadingTorrents,
        int managedTorrents)
    {
        if (!serverState.ConnectionStatus.Equals(
                "connected",
                StringComparison.OrdinalIgnoreCase))
        {
            return "Disconnected";
        }

        if (downloadingTorrents > 0)
        {
            return "Downloading";
        }

        if (managedTorrents > 0)
        {
            return "Seeding";
        }

        return "Idle";
    }

    private static bool IsDownloadingState(
        string state)
    {
        return state.Contains(
                "downloading",
                StringComparison.OrdinalIgnoreCase)
            || state.Equals(
                "metaDL",
                StringComparison.OrdinalIgnoreCase)
            || state.Equals(
                "forcedDL",
                StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsSeedingState(
        string state)
    {
        if (state.Contains(
                "paused",
                StringComparison.OrdinalIgnoreCase)
            || state.Contains(
                "stopped",
                StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return state.Equals(
                "uploading",
                StringComparison.OrdinalIgnoreCase)
            || state.EndsWith(
                "UP",
                StringComparison.OrdinalIgnoreCase);
    }

    private static string FormatEta(
        long etaSeconds)
    {
        if (etaSeconds < 0
            || etaSeconds >= 8_640_000)
        {
            return "-";
        }

        var eta =
            TimeSpan.FromSeconds(
                etaSeconds);

        if (eta.TotalHours >= 1)
        {
            return $"{(int)eta.TotalHours}h {eta.Minutes}m";
        }

        if (eta.TotalMinutes >= 1)
        {
            return $"{eta.Minutes}m";
        }

        return $"{eta.Seconds}s";
    }

    private static string FormatSpeed(
        long bytesPerSecond)
    {
        if (bytesPerSecond < 1024)
        {
            return $"{bytesPerSecond} B/s";
        }

        var kilobytes =
            bytesPerSecond / 1024.0;

        if (kilobytes < 1024)
        {
            return $"{kilobytes:0.0} KB/s";
        }

        var megabytes =
            kilobytes / 1024.0;

        return $"{megabytes:0.0} MB/s";
    }
}
