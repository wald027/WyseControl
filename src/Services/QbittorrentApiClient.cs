using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;
using WyseControl.Models.Qbittorrent;

namespace WyseControl.Services;

public class QbittorrentApiClient : IQbittorrentApiClient
{
    private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            PropertyNameCaseInsensitive = true
        };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly QbittorrentOptions _options;
    private readonly SemaphoreSlim _loginLock = new(1, 1);
    private string? _sid;

    public QbittorrentApiClient(
        IHttpClientFactory httpClientFactory,
        IOptions<QbittorrentOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public async Task<MainDataResponse> GetMainDataAsync()
    {
        var mainData =
            await GetAsync<MainDataResponse>(
                "api/v2/sync/maindata");

        foreach (var torrent in mainData.Torrents)
        {
            torrent.Value.Hash =
                torrent.Key;
        }

        return mainData;
    }

    public async Task PauseAsync(
        string hash)
    {
        await PostFormAsync(
            "api/v2/torrents/stop",
            new Dictionary<string, string>
            {
                ["hashes"] = hash
            });
    }

    public async Task ResumeAsync(
        string hash)
    {
        await PostFormAsync(
            "api/v2/torrents/start",
            new Dictionary<string, string>
            {
                ["hashes"] = hash
            });
    }

    public async Task DeleteAsync(
        string hash)
    {
        await PostFormAsync(
            "api/v2/torrents/delete",
            new Dictionary<string, string>
            {
                ["hashes"] = hash,
                ["deleteFiles"] = "false"
            });
    }

    private async Task<T> GetAsync<T>(
        string path)
    {
        await EnsureAuthenticatedAsync();

        using var response =
            await SendAuthenticatedAsync(
                () => CreateRequest(
                    HttpMethod.Get,
                    path));

        await EnsureSuccessAsync(
            response);

        var stream =
            await response.Content.ReadAsStreamAsync();

        var result =
            await JsonSerializer.DeserializeAsync<T>(
                stream,
                JsonOptions);

        return result
            ?? throw new InvalidOperationException(
                "qBittorrent returned an empty response.");
    }

    private async Task PostFormAsync(
        string path,
        Dictionary<string, string> values)
    {
        await EnsureAuthenticatedAsync();

        using var response =
            await SendAuthenticatedAsync(
                () =>
                {
                    var request =
                        CreateRequest(
                            HttpMethod.Post,
                            path);

                    request.Content =
                        new FormUrlEncodedContent(
                            values);

                    return request;
                });

        await EnsureSuccessAsync(
            response);
    }

    private async Task EnsureAuthenticatedAsync()
    {
        if (!string.IsNullOrWhiteSpace(
                _sid))
        {
            return;
        }

        await _loginLock.WaitAsync();

        try
        {
            if (!string.IsNullOrWhiteSpace(
                    _sid))
            {
                return;
            }

            using var request =
                CreateRequest(
                    HttpMethod.Post,
                    "api/v2/auth/login");

            request.Content =
                new FormUrlEncodedContent(
                    new Dictionary<string, string>
                    {
                        ["username"] = _options.Username,
                        ["password"] = _options.Password
                    });

            using var response =
                await SendAsync(
                    request);

            await EnsureSuccessAsync(
                response);

            var body =
                await response.Content.ReadAsStringAsync();

            if (!body.Equals(
                    "Ok.",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "qBittorrent authentication failed.");
            }

            if (response.Headers.TryGetValues(
                    "Set-Cookie",
                    out var setCookieHeaders))
            {
                _sid =
                    setCookieHeaders
                        .Select(ParseSid)
                        .FirstOrDefault(
                            value => !string.IsNullOrWhiteSpace(value));
            }

            if (string.IsNullOrWhiteSpace(
                    _sid))
            {
                throw new InvalidOperationException(
                    "qBittorrent did not return a session cookie.");
            }
        }
        finally
        {
            _loginLock.Release();
        }
    }

    private HttpRequestMessage CreateRequest(
        HttpMethod method,
        string path)
    {
        var baseUri =
            GetBaseUri();

        var request =
            new HttpRequestMessage(
                method,
                new Uri(
                    baseUri,
                    path));

        request.Headers.Referrer =
            baseUri;

        if (!string.IsNullOrWhiteSpace(
                _sid))
        {
            request.Headers.Add(
                "Cookie",
                $"SID={_sid}");
        }

        return request;
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request)
    {
        var client =
            _httpClientFactory.CreateClient();

        client.DefaultRequestHeaders.UserAgent.Add(
            new ProductInfoHeaderValue(
                "WyseControl",
                "1.0"));

        return await client.SendAsync(
            request);
    }

    private async Task<HttpResponseMessage> SendAuthenticatedAsync(
        Func<HttpRequestMessage> requestFactory)
    {
        using var request =
            requestFactory();

        var response =
            await SendAsync(
                request);

        if (response.StatusCode != HttpStatusCode.Forbidden)
        {
            return response;
        }

        response.Dispose();

        _sid = null;

        await EnsureAuthenticatedAsync();

        using var retryRequest =
            requestFactory();

        return await SendAsync(
            retryRequest);
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message =
            await response.Content.ReadAsStringAsync();

        throw new HttpRequestException(
            $"qBittorrent API returned {(int)response.StatusCode}: {message}");
    }

    private Uri GetBaseUri()
    {
        var baseUrl =
            _options.BaseUrl.EndsWith(
                "/",
                StringComparison.Ordinal)
                ? _options.BaseUrl
                : $"{_options.BaseUrl}/";

        return new Uri(
            baseUrl);
    }

    private static string? ParseSid(
        string setCookieHeader)
    {
        var parts =
            setCookieHeader.Split(
                ';',
                StringSplitOptions.RemoveEmptyEntries);

        var sid =
            parts.FirstOrDefault(
                part => part.TrimStart()
                    .StartsWith(
                        "SID=",
                        StringComparison.Ordinal));

        if (string.IsNullOrWhiteSpace(
                sid))
        {
            return null;
        }

        return sid.Trim()
            .Substring("SID=".Length);
    }
}
