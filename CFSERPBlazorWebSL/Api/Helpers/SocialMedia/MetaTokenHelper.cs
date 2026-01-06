using CFSERPBlazorWebSL.Api.DTO.SocialMedia.Meta;
using System.Security.Cryptography;
using System.Text;
using static System.Net.WebRequestMethods;

namespace CFSERPBlazorWebSL.Api.Helpers.SocialMedia
{
    public class MetaTokenHelper
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;
        public MetaTokenHelper(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;

        }
        public async Task<MetaLongTokenResponse> ExchangeLongLivedTokenAsync(string shortToken)
        {
            var url =
                "https://graph.facebook.com/v20.0/oauth/access_token" +
                $"?grant_type=fb_exchange_token" +
                $"&client_id={_config["Meta:AppId"]}" +
                $"&client_secret={_config["Meta:AppSecret"]}" +
                $"&fb_exchange_token={shortToken}";

            var res = await _http.GetFromJsonAsync<MetaLongTokenResponse>(url);
            return res!;
        }
        public async Task<bool> IsTokenValidAsync(string accessToken)
        {
            var url = $"https://graph.facebook.com/debug_token?input_token={accessToken}&access_token={_config["Meta:AppId"]}|{_config["Meta:AppSecret"]}";
            var res = await _http.GetFromJsonAsync<MetaDebugTokenResponse>(url);
            return res?.Data?.IsValid ?? false;
        }

        // تجديد token تلقائي
        public async Task<string> RefreshTokenIfNeededAsync(string accessToken)
        {
            var url = $"https://graph.facebook.com/debug_token?input_token={accessToken}&access_token={_config["Meta:AppId"]}|{_config["Meta:AppSecret"]}";
            var res = await _http.GetFromJsonAsync<MetaDebugTokenResponse>(url);

            if (res == null || !res.Data.IsValid)
                throw new Exception("Token غير صالح");

            // لو باقي أقل من 5 أيام نجدد
            var expireTime = DateTimeOffset.FromUnixTimeSeconds(res.Data.ExpiresAt);
            if (expireTime - DateTimeOffset.UtcNow < TimeSpan.FromDays(5))
            {
                var longToken = await ExchangeLongLivedTokenAsync(accessToken);
                return longToken.access_token;
            }

            return accessToken;
        }
        public async Task<List<PageTokenDto>> GetPageAccessTokensAsync(string userLongLivedToken)
        {
            var url = $"https://graph.facebook.com/me/accounts?access_token={userLongLivedToken}";
            var res = await _http.GetFromJsonAsync<MetaPagesResponse>(url);
            return res?.data ?? new List<PageTokenDto>();
        }
        // تأمين الـ Webhook: التحقق من أن البيانات قادمة فعلاً من فيسبوك
        /*********************************************************************************/
        /*                                                                               */
        /*                                   ValidateSignature                           */
        /*                                                                               */
        /*********************************************************************************/
        //public bool ValidateSignature(string payload, string signatureHeader)
        //{
        //    if (string.IsNullOrEmpty(signatureHeader)) return false;

        //    var secret = _config["Meta:AppSecret"];
        //    var sha256Prefix = "sha256=";
        //    if (signatureHeader.StartsWith(sha256Prefix))
        //    {
        //        var signature = signatureHeader.Substring(sha256Prefix.Length);
        //        var secretBytes = Encoding.UTF8.GetBytes(secret);
        //        var payloadBytes = Encoding.UTF8.GetBytes(payload);

        //        using var hmac = new HMACSHA256(secretBytes);
        //        var hash = hmac.ComputeHash(payloadBytes);
        //        var expectedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();

        //        return signature == expectedSignature;
        //    }
        //    return false;
        //} 
        // تأمين الـ Webhook: التحقق من أن البيانات قادمة فعلاً من فيسبوك

        /*********************************************************************************/
        /*                                                                               */
        /*                                   ValidateSignature                           */
        /*                                                                               */
        /*********************************************************************************/
        public bool ValidateSignature(string payload, string signatureHeader)
        {
            if (string.IsNullOrEmpty(signatureHeader)) return false;

            var secret = _config["Meta:AppSecret"];
            var sha256Prefix = "sha256=";
            if (signatureHeader.StartsWith(sha256Prefix))
            {
                var signature = signatureHeader.Substring(sha256Prefix.Length);
                var secretBytes = Encoding.UTF8.GetBytes(secret);
                var payloadBytes = Encoding.UTF8.GetBytes(payload);

                using var hmac = new HMACSHA256(secretBytes);
                var hash = hmac.ComputeHash(payloadBytes);
                var expectedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();

                return signature == expectedSignature;
            }
            return false;
        }
    }
}
