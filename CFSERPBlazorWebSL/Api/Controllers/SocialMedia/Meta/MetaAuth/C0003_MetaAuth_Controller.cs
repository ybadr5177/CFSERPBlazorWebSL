using CFSERPBlazorWebSL.Api.Helpers.SocialMedia;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.MetaAuth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CFSERPBlazorWebSL.Api.Controllers.SocialMedia.Meta.MetaAuth
{
    [Route("api/[controller]")]
    [ApiController]
    public class C0003_MetaAuth_Controller : ControllerBase
    {
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Injections                                  */
        /*                                                                               */
        /*********************************************************************************/
        private readonly IR_MetaAuth_Service _ir_MetaAuth_Service;
        private readonly MetaTokenHelper _tokenHelper;
        public C0003_MetaAuth_Controller(IR_MetaAuth_Service IR_MetaAuth_Service, MetaTokenHelper tokenHelper)
        {
            _ir_MetaAuth_Service = IR_MetaAuth_Service;
            _tokenHelper = tokenHelper;
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Login                                       */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet("login")]
        public IActionResult Login([FromQuery] string redirectUri, [FromQuery] string state)
        {
            var url = _ir_MetaAuth_Service.GetLoginUrl(redirectUri, state);
            return Ok(new { url });
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Callback                                    */
        /*                                                                               */
        /*********************************************************************************/
        //[HttpGet("callback")]
        //public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string redirectUri)
        //{
        //    var shortTokenResponse = await _ir_MetaAuth_Service.ExchangeCodeForTokenAsync(code, redirectUri);
        //    var longToken = await _tokenHelper.ExchangeLongLivedTokenAsync(shortTokenResponse.AccessToken);
        //    return Ok(new
        //    {
        //        AccessToken = longToken.access_token,
        //        ExpiresIn = longToken.expires_in
        //    });
        //}
        [HttpGet("callback")]
        public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string redirectUri)
        {
            // 1. استبدال الكود بتوكن قصير
            var shortTokenResponse = await _ir_MetaAuth_Service.ExchangeCodeForTokenAsync(code, redirectUri);

            // 2. استبداله بتوكن طويل الأمد (User Token)
            var longToken = await _tokenHelper.ExchangeLongLivedTokenAsync(shortTokenResponse.AccessToken);

            // 3. جلب توكنات الصفحات (Page Tokens) - هام جداً للنشر والرسائل
            var pages = await _tokenHelper.GetPageAccessTokensAsync(longToken.access_token);

            // ملاحظة: هنا يجب أن تحفظ (longToken.access_token) و (pages) في قاعدة البيانات
            return Ok(new
            {
                UserToken = longToken.access_token,
                Pages = pages
            });
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                                   RefreshToken                                */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] string accessToken)
        {
            var newToken = await _tokenHelper.RefreshTokenIfNeededAsync(accessToken);
            return Ok(new { AccessToken = newToken });
        }
    }
}
