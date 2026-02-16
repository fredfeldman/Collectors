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

        public async Task<List<ComicVineIssue>> GetAllIssuesInVolumeAsync(int volumeId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_apiKey))
                {
                    throw new InvalidOperationException("Comic Vine API key is not configured. Please set it in Preferences.");
                }

                var allIssues = new List<ComicVineIssue>();
                int offset = 0;
                int limit = 100; // ComicVine allows up to 100 results per request
                int totalResults = 0;

                do
                {
                    var url = $"{BaseUrl}/issues/?api_key={_apiKey}&format=json&filter=volume:{volumeId}&offset={offset}&limit={limit}&field_list=id,name,issue_number,cover_date,image&sort=issue_number:asc";

                    DebugLogger.Log($"Comic Vine API Request (volume issues): {url.Replace(_apiKey, "***")}");

                    var response = await _httpClient.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<ComicVineResponse<List<ComicVineIssue>>>(json);

                    if (result?.StatusCode != 1)
                    {
                        throw new Exception($"Comic Vine API error: {result?.Error ?? "Unknown error"}");
                    }

                    if (result.Results != null && result.Results.Count > 0)
                    {
                        allIssues.AddRange(result.Results);
                        totalResults = result.NumberOfTotalResults;
                        offset += limit;

                        DebugLogger.Log($"Retrieved {result.Results.Count} issues (offset {offset - limit}), total in volume: {totalResults}");
                    }
                    else
                    {
                        break;
                    }

                    // Continue if there are more results
                } while (offset < totalResults);

                DebugLogger.Log($"Comic Vine API returned {allIssues.Count} total issues for volume {volumeId}");
                return allIssues;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Getting all issues for volume {volumeId}", ex);
                throw;
            }
        }
    }
}
