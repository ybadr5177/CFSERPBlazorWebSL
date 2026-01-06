namespace CFSERPBlazorWebSL.Api.DTO.SocialMedia.Meta
{
    public class PageTokenDto
    {
        public string id { get; set; } // Page ID
        public string name { get; set; }
        public string access_token { get; set; } // Page Access Token
        public List<string> tasks { get; set; }
    }
}
