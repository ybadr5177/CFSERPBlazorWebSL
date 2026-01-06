using System.Text.Json.Serialization;

namespace CFSERPBlazorWebSL.Api.DTO.SocialMedia.Twitter
{
    public class TwitterResponseWrapper<T>
    {
        [JsonPropertyName("data")] // مهم جداً للربط
        public List<T> Data { get; set; }
    }
}
