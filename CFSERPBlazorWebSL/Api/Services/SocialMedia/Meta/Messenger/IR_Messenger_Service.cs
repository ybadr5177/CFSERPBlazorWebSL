namespace CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Messenger
{
    public interface IR_Messenger_Service
    {
        /// <summary>
        /// إرسال رسالة نصية بسيطة إلى مستخدم عبر مسنجر
        /// </summary>
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Send Message                                */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> SendMessageAsync(string pageToken, string recipientId, string message);

        /// <summary>
        /// إرسال صورة عبر رابط (URL) إلى مستخدم عبر مسنجر
        /// </summary>
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Send Image                                  */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> SendImageAsync(string pageToken, string recipientId, string imageUrl);
    }
}
