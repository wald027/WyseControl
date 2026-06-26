using WyseControl.Services;
using WyseControl.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .Configure<QbittorrentOptions>(
        builder.Configuration.GetSection("Qbittorrent"));

builder.Services.AddSingleton<IVpnService, WireGuardService>();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<SystemInfoService>();
builder.Services.AddSingleton<IVnStatService, VnStatService>();
builder.Services.AddSingleton<IQbittorrentApiClient, QbittorrentApiClient>();
builder.Services.AddSingleton<IQbittorrentService, QbittorrentService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapStatusEndpoints();
app.MapVpnEndpoints();
app.MapDownloadEndpoints();

//app.Urls.Add("http://0.0.0.0:5000");

app.Run();
