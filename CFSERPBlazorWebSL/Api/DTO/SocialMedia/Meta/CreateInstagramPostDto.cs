namespace CFSERPBlazorWebSL.Api.DTO.SocialMedia.Meta
{
    public class CreateInstagramPostDto
    {
        public string IgUserId { get; set; }
        public string ImageUrl { get; set; }
        public string Caption { get; set; }
        public string MediaType { get; set; } = "IMAGE";
    }
}
