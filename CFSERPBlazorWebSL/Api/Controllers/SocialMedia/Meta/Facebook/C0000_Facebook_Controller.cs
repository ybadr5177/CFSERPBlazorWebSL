using Autofac.Core;
using CFSERPBlazorWebSL.Api.DTO.SocialMedia.Meta;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Facebook;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CFSERPBlazorWebSL.Api.Controllers.SocialMedia.Meta.Facebook
{
    [Route("api/[controller]")]
    [ApiController]
    public class C0000_Facebook_Controller : ControllerBase
    {
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Injections                                  */
        /*                                                                               */
        /*********************************************************************************/
        private readonly IR_Facebook_Service _ir_Facebook_Service;
        public C0000_Facebook_Controller(IR_Facebook_Service IR_Facebook_Service)
        {
            _ir_Facebook_Service = IR_Facebook_Service;
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   GetPages                                    */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet("pages")]
        public async Task<IActionResult> GetPages([FromQuery] string token)
        {
            return Ok(await _ir_Facebook_Service.GetPagesAsync(token));
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   GetPosts                                    */
        /*                                                                               */
        /*********************************************************************************/

        [HttpGet("posts")]
        public async Task<IActionResult> GetPosts([FromQuery] string pageId, [FromQuery] string pageToken, [FromQuery] string after = null)
        {
            return Ok(await _ir_Facebook_Service.GetPostsWithPagingAsync(pageId, pageToken, after));
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   CreatePost                                  */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("post")]
        public async Task<IActionResult> CreatePost([FromBody] CreatePostDto dto, [FromHeader] string pageToken)
        {
            return Ok(await _ir_Facebook_Service.CreatePostAsync(dto.PageId, pageToken, dto.Message));
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   EditPost                                    */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPut("post")]
        public async Task<IActionResult> EditPost([FromBody] EditPostDto dto, [FromHeader] string pageToken)
        {
            return Ok(await _ir_Facebook_Service.EditPostAsync(dto.PostId, pageToken, dto.Message));
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   DeletePost                                  */
        /*                                                                               */
        /*********************************************************************************/

        [HttpDelete("post/{postId}")]
        public async Task<IActionResult> DeletePost(string postId, [FromHeader] string pageToken)
        {
            return Ok(await _ir_Facebook_Service.DeletePostAsync(postId, pageToken));
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   GetComments                                 */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet("comments")]
        public async Task<IActionResult> GetComments([FromQuery] string postId, [FromHeader] string pageToken)
        {
            return Ok(await _ir_Facebook_Service.GetCommentsAsync(postId, pageToken));
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   ReplyToComment                              */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("comments/reply")]
        public async Task<IActionResult> ReplyToComment([FromBody] ReplyCommentDto dto, [FromHeader] string pageToken)
        {
            return Ok(await _ir_Facebook_Service.ReplyToCommentAsync(dto.CommentId, dto.Message, pageToken));
        }
    }
}
