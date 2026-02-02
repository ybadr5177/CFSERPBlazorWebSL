//using Google.Apis.YouTube.v3;
///*Install Nuget Package for Google.Apis.YouTube.v3*/
//using Google.Apis.YouTube.v3.Data;

//namespace CFSERPBlazorWebSL.Api.Services.SocialMedia
//{
//    public class R_YouTube_Service : IR_YouTube_Service
//    {
//        /*********************************************************************************/
//        /*                                                                               */
//        /*                                   Injections                                  */
//        /*                                                                               */
//        /*********************************************************************************/
//        private readonly YouTubeService _youtubeService;

//        private readonly HttpClient _httpClient;
//        private readonly string _apiKey;
//        private readonly string _channelId;

//        public R_YouTube_Service(YouTubeService youtubeService, HttpClient httpClient, IConfiguration configuration)
//        {
//            _youtubeService = youtubeService;
//            _httpClient = httpClient;
//            _apiKey = configuration["YouTube:ApiKey"];
//            _channelId = configuration["YouTube:ChannelId"];
//        }

//        /*********************************************************************************/
//        /*                                                                               */
//        /*                             GetChannelVideosAsync                             */
//        /*                                                                               */
//        /*********************************************************************************/
//        public async Task<string> GetChannelVideosAsync()
//        {
//            var url =
//                $"https://www.googleapis.com/youtube/v3/search" +
//                $"?part=snippet" +
//                $"&channelId={_channelId}" +
//                $"&maxResults=10" +
//                $"&order=date" +
//                $"&type=video" +
//                $"&key={_apiKey}";

//            var response = await _httpClient.GetAsync(url);
//            response.EnsureSuccessStatusCode();

//            return await response.Content.ReadAsStringAsync();
//        }


//        /*********************************************************************************/
//        /*                                                                               */
//        /*                                      Gemini                                   */
//        /*                                                                               */
//        /*********************************************************************************/
//        public async Task<VideoListResponse> GetVideoDetailsAsync(string videoId)
//        {
//            var request = _youtubeService.Videos.List("snippet,statistics,contentDetails");
//            request.Id = videoId;
//            return await request.ExecuteAsync();
//        }
//        public async Task<ChannelListResponse> GetChannelDetailsAsync()
//        {
//            // "snippet" includes title/description, "statistics" includes sub count/views
//            var request = _youtubeService.Channels.List("snippet,statistics,contentDetails");
//            request.Id = _channelId;
//            return await request.ExecuteAsync();
//        }
//        public async Task<PlaylistItemListResponse> GetPlaylistItemsAsync(string playlistId, int maxResults = 10)
//        {
//            var request = _youtubeService.PlaylistItems.List("snippet,contentDetails");
//            request.PlaylistId = playlistId;
//            request.MaxResults = maxResults;
//            return await request.ExecuteAsync();
//        }
//        public async Task<SearchListResponse> SearchVideosAsync(string query, int maxResults = 10)
//        {
//            var request = _youtubeService.Search.List("snippet");
//            request.Q = query;
//            request.MaxResults = maxResults;
//            request.Type = "video";
//            return await request.ExecuteAsync();
//        }
//        public async Task<PlaylistItemListResponse> GetPlaylistItemsAsync(string playlistId, int maxResults = 50, string pageToken = "")
//        {
//            // snippet: Title, Description, Thumbnails, Position
//            // contentDetails: VideoId, VideoPublishedAt
//            var request = _youtubeService.PlaylistItems.List("snippet,contentDetails");

//            request.PlaylistId = playlistId;
//            request.MaxResults = maxResults;
//            request.PageToken = pageToken;

//            return await request.ExecuteAsync();
//        }
//        public async Task<PlaylistListResponse> GetChannelPlaylistsAsync(int maxResults = 20)
//        {
//            // snippet: Title, ChannelTitle, PublishedAt
//            // contentDetails: ItemCount (number of videos in the playlist)
//            var request = _youtubeService.Playlists.List("snippet,contentDetails");

//            request.ChannelId = _channelId;
//            request.MaxResults = maxResults;

//            return await request.ExecuteAsync();
//        }





//        // Get top-level comments for a video
//        public async Task<CommentThreadListResponse> GetVideoCommentsAsync(string videoId, int maxResults = 20, string pageToken = "")
//        {
//            var request = _youtubeService.CommentThreads.List("snippet,replies");
//            request.VideoId = videoId;
//            request.MaxResults = maxResults;
//            request.PageToken = pageToken;
//            request.Order = CommentThreadsResource.ListRequest.OrderEnum.Relevance;
//            return await request.ExecuteAsync();
//        }

//        // Get the list of categories available for videos (useful for upload forms)
//        public async Task<VideoCategoryListResponse> GetVideoCategoriesAsync(string regionCode = "US")
//        {
//            var request = _youtubeService.VideoCategories.List("snippet");
//            request.RegionCode = regionCode;
//            return await request.ExecuteAsync();
//        }

//        // Get recent activities (uploads, likes, etc.) for a specific channel
//        public async Task<ActivityListResponse> GetChannelActivitiesAsync(int maxResults = 20)
//        {
//            var request = _youtubeService.Activities.List("snippet,contentDetails");
//            request.ChannelId = _channelId;
//            request.MaxResults = maxResults;
//            return await request.ExecuteAsync();
//        }

//        // Requires OAuth2: List channels the authenticated user is subscribed to
//        public async Task<SubscriptionListResponse> GetUserSubscriptionsAsync(int maxResults = 20)
//        {
//            var request = _youtubeService.Subscriptions.List("snippet,contentDetails");
//            request.Mine = true;
//            request.MaxResults = maxResults;
//            return await request.ExecuteAsync();
//        }





//        // --- Ratings (Requires OAuth2) ---
//        public async Task RateVideoAsync(string videoId, string rating)
//        {
//            // rating options: "like", "dislike", "none"
//            var request = _youtubeService.Videos.Rate(videoId, (VideosResource.RateRequest.RatingEnum)Enum.Parse(typeof(VideosResource.RateRequest.RatingEnum), rating, true));
//            await request.ExecuteAsync();
//        }

//        // --- Live Streaming ---
//        public async Task<SearchListResponse> GetLiveStreamsAsync(string query, int maxResults = 10)
//        {
//            var request = _youtubeService.Search.List("snippet");
//            request.Q = query;
//            request.EventType = SearchResource.ListRequest.EventTypeEnum.Live;
//            request.Type = "video";
//            request.MaxResults = maxResults;
//            return await request.ExecuteAsync();
//        }

//        // --- Captions ---
//        public async Task<CaptionListResponse> GetVideoCaptionsAsync(string videoId)
//        {
//            var request = _youtubeService.Captions.List("snippet", videoId);
//            return await request.ExecuteAsync();
//        }

//        // Retrieves the ratings (like, dislike, none) that the authorized user gave to specific videos
//        public async Task<VideoGetRatingResponse> GetMyRatingsAsync(string videoIds)
//        {
//            // videoIds should be a comma-separated string of YouTube video IDs
//            var request = _youtubeService.Videos.GetRating(videoIds);

//            // This call requires OAuth2 credentials. 
//            // If using only an API Key, this will throw a 401 Unauthorized.
//            return await request.ExecuteAsync();
//        }

//        // Retrieves the list of video categories available in a specific country
//        public async Task<VideoCategoryListResponse> GetCategoriesAsync(string regionCode = "US")
//        {
//            // The "snippet" part is required to get titles like "Music" or "Gaming"
//            var request = _youtubeService.VideoCategories.List("snippet");
//            request.RegionCode = regionCode;

//            return await request.ExecuteAsync();
//        }
//    }
//}