//using CFSERPBlazorWebSL.Api.Services.SocialMedia;
//using Microsoft.AspNetCore.Mvc;

//namespace CFSERPBlazorWebSL.Api.Controllers.SocialMedia
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class C0000_YouTube_Controller : ControllerBase
//    {
//        /*********************************************************************************/
//        /*                                                                               */
//        /*                                   Injections                                  */
//        /*                                                                               */
//        /*********************************************************************************/
//        private readonly IR_YouTube_Service _ir_YouTube_Service;

//        public C0000_YouTube_Controller(IR_YouTube_Service IR_YouTube_Service)
//        {
//            _ir_YouTube_Service = IR_YouTube_Service;
//        }

//        /*********************************************************************************/
//        /*                                                                               */
//        /*                           GetChannelVideosAsync                               */
//        /*                                                                               */
//        /*********************************************************************************/
//        [HttpGet("videos")]
//        public async Task<IActionResult> GetVideos()
//        {
//            var data = await _ir_YouTube_Service.GetChannelVideosAsync();
//            return Ok(data); // JSON جاهز
//        }


//        /*********************************************************************************/
//        /*                                                                               */
//        /*                                      Gemini                                   */
//        /*                                                                               */
//        /*********************************************************************************/
//        [HttpGet("video/{videoId}")]
//        public async Task<IActionResult> GetVideoDetails(string videoId)
//        {
//            var result = await _ir_YouTube_Service.GetVideoDetailsAsync(videoId);
//            return result != null ? Ok(result) : NotFound();
//        }

//        [HttpGet("channel")]
//        public async Task<IActionResult> GetMyChannelDetails()
//        {
//            var result = await _ir_YouTube_Service.GetChannelDetailsAsync();
//            return Ok(result);
//        }

//        [HttpGet("playlists")]
//        public async Task<IActionResult> GetPlaylists([FromQuery] int maxResults = 20)
//        {
//            var result = await _ir_YouTube_Service.GetChannelPlaylistsAsync(maxResults);
//            return Ok(result);
//        }

//        [HttpGet("playlist/{playlistId}/items")]
//        public async Task<IActionResult> GetPlaylistItems(
//            string playlistId,
//            [FromQuery] int maxResults = 10,
//            [FromQuery] string pageToken = "")
//        {
//            // This handles both overloads by passing the optional pageToken
//            var result = await _ir_YouTube_Service.GetPlaylistItemsAsync(playlistId, maxResults, pageToken);
//            return Ok(result);
//        }

//        [HttpGet("search")]
//        public async Task<IActionResult> Search([FromQuery] string query, [FromQuery] int maxResults = 10)
//        {
//            if (string.IsNullOrWhiteSpace(query)) return BadRequest("Search query cannot be empty.");

//            var result = await _ir_YouTube_Service.SearchVideosAsync(query, maxResults);
//            return Ok(result);
//        }





//        // --- Engagement & Social ---

//        [HttpGet("video/{videoId}/comments")]
//        public async Task<IActionResult> GetComments(string videoId, [FromQuery] int maxResults = 20, [FromQuery] string pageToken = "")
//        {
//            var result = await _ir_YouTube_Service.GetVideoCommentsAsync(videoId, maxResults, pageToken);
//            return Ok(result);
//        }

//        [HttpGet("me/subscriptions")]
//        public async Task<IActionResult> GetMySubscriptions([FromQuery] int maxResults = 20)
//        {
//            // Note: This requires OAuth2 authentication to be configured
//            var result = await _ir_YouTube_Service.GetUserSubscriptionsAsync(maxResults);
//            return Ok(result);
//        }

//        [HttpGet("channel/{channelId}/activities")]
//        public async Task<IActionResult> GetActivities(string channelId, [FromQuery] int maxResults = 20)
//        {
//            var result = await _ir_YouTube_Service.GetChannelActivitiesAsync(maxResults);
//            return Ok(result);
//        }

//        // --- Advanced Search ---

//        [HttpGet("search/advanced")]
//        public async Task<IActionResult> SearchAdvanced(
//            [FromQuery] string query,
//            [FromQuery] string order = "relevance",
//            [FromQuery] int maxResults = 10)
//        {
//            if (string.IsNullOrWhiteSpace(query)) return BadRequest("Query is required.");

//            var result = await _ir_YouTube_Service.SearchVideosAsync(query, maxResults);
//            // If you implemented the 'order' logic in your service, pass it here
//            return Ok(result);
//        }

//        [HttpGet("live")]
//        public async Task<IActionResult> GetLiveContent([FromQuery] string query = "news")
//        {
//            var result = await _ir_YouTube_Service.GetLiveStreamsAsync(query);
//            return Ok(result);
//        }

//        // --- Engagement & Feedback ---

//        [HttpGet("ratings")]
//        public async Task<ActionResult<VideoGetRatingResponse>> GetMyRatings([FromQuery] string videoIds)
//        {
//            // videoIds: comma-separated list of IDs
//            var result = await _ir_YouTube_Service.GetMyRatingsAsync(videoIds);
//            return Ok(result);
//        }

//        [HttpPost("rate")]
//        public async Task<IActionResult> RateVideo([FromQuery] string videoId, [FromQuery] string rating)
//        {
//            // Valid ratings: "like", "dislike", "none"
//            await _ir_YouTube_Service.RateVideoAsync(videoId, rating);
//            return NoContent();
//        }

//        // --- Captions & Localization ---

//        [HttpGet("video/{videoId}/captions")]
//        public async Task<ActionResult<CaptionListResponse>> GetCaptions(string videoId)
//        {
//            var result = await _ir_YouTube_Service.GetVideoCaptionsAsync(videoId);
//            return Ok(result);
//        }

//        // --- Live Streaming Metadata ---

//        [HttpGet("live/search")]
//        public async Task<ActionResult<SearchListResponse>> SearchLiveStreams([FromQuery] string query, [FromQuery] int maxResults = 10)
//        {
//            var result = await _ir_YouTube_Service.GetLiveStreamsAsync(query, maxResults);
//            return Ok(result);
//        }

//        // --- Video Organization ---

//        [HttpGet("categories")]
//        public async Task<ActionResult<VideoCategoryListResponse>> GetCategories([FromQuery] string regionCode = "US")
//        {
//            var result = await _ir_YouTube_Service.GetCategoriesAsync(regionCode);
//            return Ok(result);
//        }
//    }
//}