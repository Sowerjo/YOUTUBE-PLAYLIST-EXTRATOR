using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PlaylistYouTubeExtractor.Services
{
    public class PlaylistNotFoundException : Exception
    {
        public PlaylistNotFoundException(string message) : base(message) { }
    }

    public class PlaylistPrivateException : Exception
    {
        public PlaylistPrivateException(string message) : base(message) { }
    }

    public class YouTubePlaylistExtractor
    {
        private readonly HttpClient _http = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = true,
            AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
        });

        public YouTubePlaylistExtractor()
        {
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Safari/537.36");
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/html"));
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _http.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
            _http.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("deflate"));
            _http.DefaultRequestHeaders.AcceptLanguage.Add(new StringWithQualityHeaderValue("en-US"));
        }

        public async Task<List<string>> GetPlaylistVideoUrlsAsync(string playlistId, CancellationToken ct)
        {
            var ids = new List<string>();
            var seen = new HashSet<string>();
            var tokenSeen = new HashSet<string>();
            var tokenQueue = new Queue<string>();
            var initialUrl = $"https://www.youtube.com/playlist?list={Uri.EscapeDataString(playlistId)}&hl=en&persist_hl=1";

            using var resp = await _http.GetAsync(initialUrl, ct);
            var html = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode)
            {
                if ((int)resp.StatusCode == 404)
                    throw new PlaylistNotFoundException("Playlist não encontrada.");
                throw new Exception($"Falha ao carregar a playlist ({(int)resp.StatusCode}).");
            }

            if (html.Contains("This playlist is private") || html.Contains("playlist is private"))
                throw new PlaylistPrivateException("Playlist privada.");

            var ytiJson = ExtractJsonObject(html, "ytInitialData");
            if (string.IsNullOrEmpty(ytiJson))
                throw new Exception("Não foi possível localizar os dados iniciais da playlist.");

            using var doc = JsonDocument.Parse(ytiJson);
            CollectVideoIds(doc.RootElement, seen, ids);
            CollectContinuationTokens(doc.RootElement, tokenSeen, tokenQueue);

            var apiKey = RegexMatch(html, "\\\"INNERTUBE_API_KEY\\\"\\s*:\\s*\\\"(.*?)\\\"");
            var clientVersion = RegexMatch(html, "\\\"INNERTUBE_CLIENT_VERSION\\\"\\s*:\\s*\\\"(.*?)\\\"");
            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(clientVersion))
                return ToUrls(ids);

            int safety = 0;
            while (tokenQueue.Count > 0 && safety < 2000)
            {
                safety++;
                var continuation = tokenQueue.Dequeue();
                var browseUrl = $"https://www.youtube.com/youtubei/v1/browse?key={apiKey}";
                var payload = new
                {
                    context = new
                    {
                        client = new
                        {
                            clientName = "WEB",
                            clientVersion = clientVersion,
                            hl = "en",
                            gl = "US"
                        }
                    },
                    continuation = continuation
                };

                var req = new HttpRequestMessage(HttpMethod.Post, browseUrl)
                {
                    Content = new StringContent(JsonSerializer.Serialize(payload))
                };
                req.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                req.Headers.TryAddWithoutValidation("Origin", "https://www.youtube.com");
                req.Headers.TryAddWithoutValidation("Referer", initialUrl);
                req.Headers.TryAddWithoutValidation("X-YouTube-Client-Name", "1");
                req.Headers.TryAddWithoutValidation("X-YouTube-Client-Version", clientVersion);

                using var contResp = await _http.SendAsync(req, ct);
                var contBody = await contResp.Content.ReadAsStringAsync(ct);
                if (!contResp.IsSuccessStatusCode)
                    break;

                using var contDoc = JsonDocument.Parse(contBody);
                CollectVideoIds(contDoc.RootElement, seen, ids);
                CollectContinuationTokens(contDoc.RootElement, tokenSeen, tokenQueue);
            }

            return ToUrls(ids);
        }

        private static List<string> ToUrls(List<string> ids)
        {
            var urls = new List<string>(ids.Count);
            foreach (var vid in ids)
            {
                var videoUrl = $"https://www.youtube.com/watch?v={vid}";
                if (IsValidYouTubeUrl(videoUrl))
                    urls.Add(videoUrl);
            }
            return urls;
        }

        private static void CollectContinuationTokens(JsonElement root, HashSet<string> tokenSeen, Queue<string> tokenQueue)
        {
            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in root.EnumerateObject())
                {
                    var name = prop.Name;
                    var val = prop.Value;
                    if ((name == "token" || name == "continuation") && val.ValueKind == JsonValueKind.String)
                    {
                        var tok = val.GetString();
                        if (!string.IsNullOrEmpty(tok) && tokenSeen.Add(tok)) tokenQueue.Enqueue(tok!);
                    }
                    CollectContinuationTokens(val, tokenSeen, tokenQueue);
                }
            }
            else if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray())
                {
                    CollectContinuationTokens(item, tokenSeen, tokenQueue);
                }
            }
        }

        private static void CollectVideoIds(JsonElement root, HashSet<string> seen, List<string> ids)
        {
            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in root.EnumerateObject())
                {
                    if (prop.NameEquals("playlistVideoRenderer"))
                    {
                        var pvr = prop.Value;
                        if (pvr.ValueKind == JsonValueKind.Object && pvr.TryGetProperty("videoId", out var vid) && vid.ValueKind == JsonValueKind.String)
                        {
                            var v = vid.GetString()!;
                            if (seen.Add(v)) ids.Add(v);
                        }
                    }
                    CollectVideoIds(prop.Value, seen, ids);
                }
            }
            else if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray())
                {
                    CollectVideoIds(item, seen, ids);
                }
            }
        }

        private static string ExtractJsonObject(string source, string variableName)
        {
            // Attempts to extract JSON following patterns like: "ytInitialData" = {...}; or window["ytInitialData"] = {...};
            var idx = source.IndexOf(variableName, StringComparison.Ordinal);
            if (idx < 0) return string.Empty;
            // Find first '{' after variable name
            var braceStart = source.IndexOf('{', idx);
            if (braceStart < 0) return string.Empty;
            int depth = 0;
            for (int i = braceStart; i < source.Length; i++)
            {
                char c = source[i];
                if (c == '{') depth++;
                else if (c == '}')
                {
                    depth--;
                    if (depth == 0)
                    {
                        return source.Substring(braceStart, i - braceStart + 1);
                    }
                }
            }
            return string.Empty;
        }

        private static string RegexMatch(string text, string pattern)
        {
            var m = Regex.Match(text, pattern);
            return m.Success ? m.Groups[1].Value : string.Empty;
        }

        public static bool IsValidYouTubeUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            // Basic validation for YouTube watch URL
            return Uri.TryCreate(url, UriKind.Absolute, out var u)
                   && (u.Host.Contains("youtube.com") || u.Host.Contains("youtu.be"))
                   && (u.Query.Contains("v=") || u.AbsolutePath.Length > 1);
        }
    }

    // API-model classes removed; using dynamic JsonDocument for scraping
}
