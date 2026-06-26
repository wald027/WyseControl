using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using WyseControl.Services;

namespace WyseControl.Endpoints;

public static class DownloadEndpoints
{
    public static void MapDownloadEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapGet(
            "/api/downloads/status",
            async (IQbittorrentService service) =>
            {
                return Results.Ok(
                    await service.GetStatusAsync());
            });

        app.MapGet(
            "/api/downloads/list",
            async (IQbittorrentService service) =>
            {
                return Results.Ok(
                    await service.GetDownloadsAsync());
            });

        app.MapPost(
            "/api/downloads/start",
            async (IQbittorrentService service) =>
            {
                await service.StartAsync();

                return Results.Ok();
            });

        app.MapPost(
            "/api/downloads/stop",
            async (IQbittorrentService service) =>
            {
                await service.StopAsync();

                return Results.Ok();
            });

        app.MapPost(
            "/api/downloads/pause/{hash}",
            async (
                string hash,
                IQbittorrentService service) =>
            {
                await service.PauseAsync(
                    hash);

                return Results.Ok();
            });

        app.MapPost(
            "/api/downloads/resume/{hash}",
            async (
                string hash,
                IQbittorrentService service) =>
            {
                await service.ResumeAsync(
                    hash);

                return Results.Ok();
            });

        app.MapDelete(
            "/api/downloads/{hash}",
            async (
                string hash,
                IQbittorrentService service) =>
            {
                await service.DeleteAsync(
                    hash);

                return Results.Ok();
            });
    }
}
