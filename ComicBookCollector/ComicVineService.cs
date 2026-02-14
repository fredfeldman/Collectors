using System.Net.Http;
using System.Text.Json;
using System.Web;

namespace ComicBookCollector
{
    public class ComicVineService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://comicvine.gamespot.com/api";

        public ComicVineService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "ComicBookCollector/1.0");
        }

        public async Task<List<ComicVineIssue>> SearchIssuesAsync(string query, int maxResults = 20)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_apiKey))
                {
                    throw new InvalidOperationException("Comic Vine API key is not configured. Please set it in Preferences.");
                }

                var encodedQuery = HttpUtility.UrlEncode(query);
                var url = $"{BaseUrl}/search/?api_key={_apiKey}&format=json&resources=issue&query={encodedQuery}&limit={maxResults}&field_list=id,name,issue_number,volume,cover_date,image";

                DebugLogger.Log($"Comic Vine API Request: {url.Replace(_apiKey, "***")}");

                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ComicVineResponse<List<ComicVineIssue>>>(json);

                if (result?.StatusCode != 1)
                {
                    throw new Exception($"Comic Vine API error: {result?.Error ?? "Unknown error"}");
                }

                DebugLogger.Log($"Comic Vine API returned {result.Results?.Count ?? 0} results");
                return result.Results ?? new List<ComicVineIssue>();
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Comic Vine search", ex);
                throw;
            }
        }

        public async Task<ComicVineIssue?> GetIssueDetailsAsync(int issueId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_apiKey))
                {
                    throw new InvalidOperationException("Comic Vine API key is not configured.");
                }

                var url = $"{BaseUrl}/issue/4000-{issueId}/?api_key={_apiKey}&format=json&field_list=id,name,issue_number,volume,description,cover_date,image,person_credits";

                DebugLogger.Log($"Comic Vine API Request (details): {url.Replace(_apiKey, "***")}");

                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ComicVineResponse<ComicVineIssue>>(json);

                if (result?.StatusCode != 1)
                {
                    throw new Exception($"Comic Vine API error: {result?.Error ?? "Unknown error"}");
                }

                DebugLogger.Log($"Comic Vine API returned issue details");
                return result.Results;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Comic Vine get issue details", ex);
                throw;
            }
        }

        public async Task<byte[]?> DownloadCoverImageAsync(string imageUrl)
        {
            try
            {
                var response = await _httpClient.GetAsync(imageUrl);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsByteArrayAsync();
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Downloading cover from {imageUrl}", ex);
                return null;
            }
        }
    }
}
