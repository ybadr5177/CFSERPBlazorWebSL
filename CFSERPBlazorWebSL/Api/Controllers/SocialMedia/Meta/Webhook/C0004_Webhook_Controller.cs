using Autofac.Core;
using CFSERPBlazorWebSL.Api.Helpers.SocialMedia;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Webhook;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace CFSERPBlazorWebSL.Api.Controllers.SocialMedia.Meta.Webhook
{

    [Route("api/[controller]")]
    [ApiController]
    public class C0004_Webhook_Controller : ControllerBase
    {
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Injections                                  */
        /*                                                                               */
        /*********************************************************************************/
        private readonly IR_Webhook_Service _ir_Webhook_Service;
        private const string VERIFY_TOKEN = "YOUR_VERIFY_TOKEN";
        private readonly MetaTokenHelper _tokenHelper;

        public C0004_Webhook_Controller(IR_Webhook_Service IR_Webhook_Service, MetaTokenHelper tokenHelper)
        {
            _ir_Webhook_Service = IR_Webhook_Service;
            _tokenHelper = tokenHelper;
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Verify                                      */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        public IActionResult Verify(string hub_mode, string hub_verify_token, string hub_challenge)
        {
            if (_ir_Webhook_Service.Verify(hub_mode, hub_verify_token, hub_challenge, VERIFY_TOKEN))
                return Ok(hub_challenge);

            return Unauthorized();
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Receive                                     */
        /*                                                                               */
        /*********************************************************************************/

        //[HttpPost]
        //public async Task<IActionResult> Receive([FromBody] object payload)
        //{

        //    await _ir_Webhook_Service.HandleEventAsync(payload.ToString());
        //    return Ok();
        //}
        [HttpPost]
        public async Task<IActionResult> Receive()
        {
            // قراءة الـ Body كـ string للتحقق من التوقيع
            using var reader = new StreamReader(Request.Body);
            var payload = await reader.ReadToEndAsync();

            var signature = Request.Headers["X-Hub-Signature-256"].ToString();

            // التحقق من أن المرسل هو فيسبوك فعلاً
            if (!_tokenHelper.ValidateSignature(payload, signature))
            {
                return Unauthorized("Invalid Signature");
            }

            await _ir_Webhook_Service.HandleEventAsync(payload);
            return Ok();
        }

    }
}
