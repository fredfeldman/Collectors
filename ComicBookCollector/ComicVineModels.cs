using System.Text.Json.Serialization;

namespace ComicBookCollector
{
    // API Response models
    public class ComicVineResponse<T>
    {
        [JsonPropertyName("status_code")]
        public int StatusCode { get; set; }
        
        [JsonPropertyName("error")]
        public string Error { get; set; } = string.Empty;
        
        [JsonPropertyName("results")]
        public T? Results { get; set; }
        
        [JsonPropertyName("number_of_total_results")]
        public int NumberOfTotalResults { get; set; }
    }

    public class ComicVineIssue
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        
        [JsonPropertyName("issue_number")]
        public string IssueNumber { get; set; } = string.Empty;
        
        [JsonPropertyName("volume")]
        public ComicVineVolume? Volume { get; set; }
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        
        [JsonPropertyName("cover_date")]
        public string? CoverDate { get; set; }
        
        [JsonPropertyName("image")]
        public ComicVineImage? Image { get; set; }
        
        [JsonPropertyName("person_credits")]
        public List<ComicVinePerson>? PersonCredits { get; set; }
    }

    public class ComicVineVolume
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonPropertyName("publisher")]
        public ComicVinePublisher? Publisher { get; set; }
        
        [JsonPropertyName("start_year")]
        public string? StartYear { get; set; }
    }

    public class ComicVinePublisher
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }

    public class ComicVineImage
    {
        [JsonPropertyName("small_url")]
        public string? SmallUrl { get; set; }
        
        [JsonPropertyName("medium_url")]
        public string? MediumUrl { get; set; }
        
        [JsonPropertyName("thumb_url")]
        public string? ThumbUrl { get; set; }
        
        [JsonPropertyName("original_url")]
        public string? OriginalUrl { get; set; }
    }

    public class ComicVinePerson
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonPropertyName("role")]
        public string? Role { get; set; }
    }
}
