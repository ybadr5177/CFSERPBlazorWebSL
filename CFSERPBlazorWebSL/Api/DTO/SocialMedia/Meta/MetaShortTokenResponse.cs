namespace CFSERPBlazorWebSL.Api.DTO.SocialMedia.Meta
{
    public class MetaShortTokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string TokenType { get; set; } = "bearer";
        public long ExpiresIn { get; set; }
    }
}
