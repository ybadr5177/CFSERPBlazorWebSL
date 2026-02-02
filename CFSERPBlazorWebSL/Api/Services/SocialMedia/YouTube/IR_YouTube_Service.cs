
///*Install Nuget Package Google.Apis.YouTube.v3*/

//namespace CFSERPBlazorWebSL.Api.Services.SocialMedia
//{
//    public interface IR_YouTube_Service
//    {
//        /*********************************************************************************/
//        /*                                                                               */
//        /*                           GetChannelVideosAsync                               */
//        /*                                                                               */
//        /*********************************************************************************/
//        Task<string> GetChannelVideosAsync();

//        /*********************************************************************************/
//        /*                                                                               */
//        /*                           Gemini                                              */
//        /*                                                                               */
//        /*********************************************************************************/
//        Task<VideoListResponse> GetVideoDetailsAsync(string videoId);
        
//        Task<ChannelListResponse> GetChannelDetailsAsync();
        
//        Task<PlaylistItemListResponse> GetPlaylistItemsAsync(string playlistId, int maxResults = 10);
//        Task<PlaylistItemListResponse> GetPlaylistItemsAsync(string playlistId, int maxResults = 50, string pageToken = "");

//        Task<PlaylistListResponse> GetChannelPlaylistsAsync(int maxResults = 20);

//        Task<SearchListResponse> SearchVideosAsync(string query, int maxResults = 10);



//        // Social & Engagement
//        Task<CommentThreadListResponse> GetVideoCommentsAsync(string videoId, int maxResults = 20, string pageToken = "");
//        Task<SubscriptionListResponse> GetUserSubscriptionsAsync(int maxResults = 20);

//        // Metadata & Categories
//        Task<VideoCategoryListResponse> GetVideoCategoriesAsync(string regionCode = "US");

//        // Statistics & Activities
//        Task<ActivityListResponse> GetChannelActivitiesAsync(int maxResults = 20);





//        // Engagement & Feedback
//        Task<VideoGetRatingResponse> GetMyRatingsAsync(string videoIds); // Check if you liked/disliked a video
//        Task RateVideoAsync(string videoId, string rating); // "like", "dislike", or "none"

//        // Captions & Localization
//        Task<CaptionListResponse> GetVideoCaptionsAsync(string videoId);

//        // Live Streaming Metadata
//        Task<SearchListResponse> GetLiveStreamsAsync(string query, int maxResults = 10);

//        // Video Organization
//        Task<VideoCategoryListResponse> GetCategoriesAsync(string regionCode = "US");
//    }
//}
