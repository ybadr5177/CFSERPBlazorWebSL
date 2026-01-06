using Autofac.Core;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Messenger;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CFSERPBlazorWebSL.Api.Controllers.SocialMedia.Meta.Messenger
{
    [Route("api/[controller]")]
    [ApiController]
    public class C0002_Messenger_Controller : ControllerBase
    {
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Injections                                  */
        /*                                                                               */
        /*********************************************************************************/
        private readonly IR_Messenger_Service _ir_Messenger_Service;
        public C0002_Messenger_Controller(IR_Messenger_Service IR_Messenger_Service)
        {
            _ir_Messenger_Service = IR_Messenger_Service;
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Send                                        */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("send")]
        public async Task<IActionResult> Send(string recipientId, string message, [FromHeader] string pageToken)
        {
            return Ok(await _ir_Messenger_Service.SendMessageAsync(pageToken, recipientId, message));
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   SendImage                                   */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("send-image")]
        public async Task<IActionResult> SendImage([FromQuery] string recipientId, [FromQuery] string imageUrl, [FromHeader] string pageToken)
        {
            return Ok(await _ir_Messenger_Service.SendImageAsync(pageToken, recipientId, imageUrl));
        }
    }
}
