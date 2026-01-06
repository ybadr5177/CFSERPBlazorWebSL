namespace CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Instagram
{
    public interface IR_Instagram_Service
    {
        /*********************************************************************************/
        /*                                                                               */
        /*                             Account Info                                      */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> GetAccountAsync(string igUserId, string token);

        /*********************************************************************************/
        /*                                                                               */
        /*                             Get Media                                         */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> GetMediaAsync(string igUserId, string token);
        /*********************************************************************************/
        /*                                                                               */
        /*                              Get Media With Paging                            */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> GetMediaWithPagingAsync(string igUserId, string token, string afterCursor = null);

        // 3️⃣ Content Publishing (The 2-Step Process)
        /*********************************************************************************/
        /*                                                                               */
        /*                             Create Media Container                            */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> CreateMediaAsync(string igUserId, string imageUrl, string caption, string token);
        /*********************************************************************************/
        /*                                                                               */
        /*                             Publish Media                                     */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> PublishMediaAsync(string igUserId, string creationId, string token);

        // 4️⃣ Management
        /*********************************************************************************/
        /*                                                                               */
        /*                             Delete Media                                      */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> DeleteMediaAsync(string mediaId, string token);
    }
}
