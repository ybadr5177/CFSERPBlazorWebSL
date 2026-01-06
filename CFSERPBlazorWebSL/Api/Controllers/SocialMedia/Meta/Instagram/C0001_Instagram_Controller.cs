using Autofac.Core;
using CFSERPBlazorWebSL.Api.DTO.SocialMedia.Meta;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Facebook;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Instagram;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CFSERPBlazorWebSL.Api.Controllers.SocialMedia.Meta.Instagram
{

    [Route("api/[controller]")]
    [ApiController]
    public class C0001_Instagram_Controller : ControllerBase
    {
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Injections                                  */
        /*                                                                               */
        /*********************************************************************************/
        private readonly IR_Instagram_Service _ir_Instagram_Service;

        public C0001_Instagram_Controller(IR_Instagram_Service IR_Instagram_Service)
        {
            _ir_Instagram_Service = IR_Instagram_Service;
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   GetMedia                                    */
        /*                                                                               */
        /*********************************************************************************/

        [HttpGet("media")]
        public async Task<IActionResult> GetMedia([FromQuery] string igUserId, [FromHeader] string token, [FromQuery] string after = null)
        {
            return Ok(await _ir_Instagram_Service.GetMediaWithPagingAsync(igUserId, token, after));
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   CreatePost                                  */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("post")]
        public async Task<IActionResult> CreatePost([FromBody] CreateInstagramPostDto dto, [FromHeader] string token)
        {
            var container = await _ir_Instagram_Service.CreateMediaAsync(dto.IgUserId, dto.ImageUrl, dto.Caption, token);
            return Ok(container);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   PublishMedia                                */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("publish")]
        public async Task<IActionResult> PublishMedia([FromBody] PublishInstagramMediaDto dto, [FromHeader] string token)
        {
            return Ok(await _ir_Instagram_Service.PublishMediaAsync(dto.IgUserId, dto.CreationId, token));
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   DeleteMedia                                 */
        /*                                                                               */
        /*********************************************************************************/
        [HttpDelete("media/{mediaId}")]
        public async Task<IActionResult> DeleteMedia(string mediaId, [FromHeader] string token)
        {
            return Ok(await _ir_Instagram_Service.DeleteMediaAsync(mediaId, token));
        }
    }
}
