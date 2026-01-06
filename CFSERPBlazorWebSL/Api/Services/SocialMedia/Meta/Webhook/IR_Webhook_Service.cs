namespace CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Webhook
{
    public interface IR_Webhook_Service
    {
        // التحقق من هوية ميتا عند ربط الويب هوك لأول مرة
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Verify                                      */
        /*                                                                               */
        /*********************************************************************************/
        bool Verify(string mode, string token, string challenge, string verifyToken);

        // استقبال ومعالجة البيانات المرسلة من ميتا (رسائل، تعليقات، إلخ)
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Exchange Code For Token                     */
        /*                                                                               */
        /*********************************************************************************/
        Task HandleEventAsync(string payload);
    }
}
