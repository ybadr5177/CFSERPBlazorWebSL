namespace CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Facebook
{
    public interface IR_Facebook_Service
    {
        /*********************************************************************************/
        /*                                                                               */
        /*                             Get Pages                                         */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> GetPagesAsync(string userToken);

        /*********************************************************************************/
        /*                                                                               */
        /*                             Create Post                                       */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> CreatePostAsync(string pageId, string pageToken, string message);
        /*********************************************************************************/
        /*                                                                               */
        /*                             Get Page Posts                                    */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> GetPostsAsync(string pageId, string pageToken);

        /*********************************************************************************/
        /*                                                                               */
        /*                             Get Posts With PagingAsync                        */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> GetPostsWithPagingAsync(string pageId, string pageToken, string afterCursor = null);
        /*********************************************************************************/
        /*                                                                               */
        /*                             Edit Post                                         */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> EditPostAsync(string postId, string pageToken, string message);
        /*********************************************************************************/
        /*                                                                               */
        /*                            Delete Post                                        */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> DeletePostAsync(string postId, string pageToken);

        /*********************************************************************************/
        /*                                                                               */
        /*                             Get Comments                                      */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> GetCommentsAsync(string postId, string pageToken);
        /*********************************************************************************/
        /*                                                                               */
        /*                             Reply to Comment                                  */
        /*                                                                               */
        /*********************************************************************************/
        Task<string> ReplyToCommentAsync(string commentId, string message, string pageToken);
    }
}
