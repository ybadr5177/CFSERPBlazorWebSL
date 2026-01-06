using CFSERPBlazorWebSL.Api.DTO.SocialMedia.Twitter;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Twitter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CFSERPBlazorWebSL.Api.Controllers.SocialMedia.Twitter
{
    [Route("api/[controller]")]
    [ApiController]
    public class C0000_Twitter_Controller : ControllerBase
    {
        /*********************************************************************************/
        /*                                                                               */
        /*                                   Injections                                  */
        /*                                                                               */
        /*********************************************************************************/
        private readonly IR_Twitter_Service _ir_Twitter_Service;

        public C0000_Twitter_Controller(IR_Twitter_Service IR_Twitter_Service)
        {
            _ir_Twitter_Service = IR_Twitter_Service;

        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetUser                                          */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        [Route("user/{username}")]
        public async Task<IActionResult> GetUser(string username)
        {
            try
            {
                // استدعاء الخدمة
                var rawData = await _ir_Twitter_Service.GetUserAsync(username);

                // لو حابب تحول الـ JSON إلى كائن
                var userData = System.Text.Json.JsonSerializer.Deserialize<UserResponse>(rawData);

                // مثال على معالجة البيانات قبل الإرجاع
                var result = new
                {
                    userData.Id,
                    userData.Name,
                    userData.Username,
                    // إضافة أي معالجة أخرى هنا
                };

                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, $"حدث خطأ أثناء جلب البيانات: {ex.Message}");
            }
        }

        // نموذج للـ Response من منصة X

        /*********************************************************************************/
        /*                                                                               */
        /*                              GetMyTweets                                      */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        [Route("mytweets")]
        public async Task<IActionResult> GetMyTweets()
        {
            var rawTweets = await _ir_Twitter_Service.GetMyTweetsAsync();
            var tweets = JsonSerializer.Deserialize<TwitterResponseWrapper<TweetResponse>>(rawTweets);

            return Ok(tweets);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetTweetReplies                                  */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        [Route("tweet/{id}/replies")]
        public async Task<IActionResult> GetTweetReplies(string id)
        {
            var rawReplies = await _ir_Twitter_Service.GetTweetRepliesAsync(id);
            var replies = JsonSerializer.Deserialize<TwitterResponseWrapper<ReplyResponse>> (rawReplies);

            return Ok(replies);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetMyData                                        */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        [Route("me")]
        public async Task<IActionResult> GetMyData()
        {
            var rawData = await _ir_Twitter_Service.GetMyDataAsync();
            var myData = JsonSerializer.Deserialize<UserResponse>(rawData);
            return Ok(myData);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetUserTweets                                    */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        [Route("user/{userId}/tweets")]
        public async Task<IActionResult> GetUserTweets(string userId)
        {
            var rawData = await _ir_Twitter_Service.GetUserTweetsAsync(userId);
            var tweets = JsonSerializer.Deserialize<TwitterResponseWrapper<TweetResponse>>(rawData);
            return Ok(tweets);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetUserLikes                                     */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        [Route("user/{userId}/likes")]
        public async Task<IActionResult> GetUserLikes(string userId)
        {
            var rawData = await _ir_Twitter_Service.GetUserLikesAsync(userId);
            var likes = JsonSerializer.Deserialize<TwitterResponseWrapper<TweetResponse>>(rawData);
            return Ok(likes);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetUserFollowers                                 */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        [Route("user/{userId}/followers")]
        public async Task<IActionResult> GetUserFollowers(string userId)
        {
            var rawData = await _ir_Twitter_Service.GetUserFollowersAsync(userId);
            var followers = JsonSerializer.Deserialize<TwitterResponseWrapper<UserResponse>>(rawData);
            return Ok(followers);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetUserFollowing                                 */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        [Route("user/{userId}/following")]
        public async Task<IActionResult> GetUserFollowing(string userId)
        {
            var rawData = await _ir_Twitter_Service.GetUserFollowingAsync(userId);
            var following = JsonSerializer.Deserialize<TwitterResponseWrapper<UserResponse>> (rawData);
            return Ok(following);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              SearchTweets                                     */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        [Route("search")]
        public async Task<IActionResult> SearchTweets([FromQuery] string query)
        {
            var rawData = await _ir_Twitter_Service.SearchTweetsAsync(query);
            var tweets = JsonSerializer.Deserialize<TwitterResponseWrapper<TweetResponse>>(rawData);
            return Ok(tweets);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetMentions                                      */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet]
        [Route("user/{userId}/mentions")]
        public async Task<IActionResult> GetMentions(string userId)
        {
            var rawData = await _ir_Twitter_Service.GetMentionsAsync(userId);
            var mentions = JsonSerializer.Deserialize<TwitterResponseWrapper<TweetResponse>>(rawData);
            return Ok(mentions);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              PostTweet                                        */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("tweet")]
        public async Task<IActionResult> PostTweet([FromBody] string text)
        {
            var result = await _ir_Twitter_Service.PostTweetAsync(text);
            return Ok(result);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              Follow                                           */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("user/{myId}/follow/{targetId}")]
        public async Task<IActionResult> Follow(string myId, string targetId)
        {
            var result = await _ir_Twitter_Service.FollowUserAsync(myId, targetId);
            return Ok(result);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetUsage                                         */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet("usage")]
        public async Task<IActionResult> GetUsage()
        {
            var result = await _ir_Twitter_Service.GetUsageAsync();
            return Ok(result);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetUserById                                      */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet("user/id/{userId}")]
        public async Task<IActionResult> GetUserById(string userId)
        {
            var result = await _ir_Twitter_Service.GetUserByIdAsync(userId);
            return Ok(result);
        }

        // 2. إلغاء متابعة مستخدم (كان مفقوداً في الكنترولر)
        /*********************************************************************************/
        /*                                                                               */
        /*                              Unfollow                                         */
        /*                                                                               */
        /*********************************************************************************/
        [HttpDelete("user/{myId}/unfollow/{targetId}")]
        public async Task<IActionResult> Unfollow(string myId, string targetId)
        {
            var result = await _ir_Twitter_Service.UnfollowUserAsync(myId, targetId);
            return Ok(result);
        }

        // 3. الإعجاب بتغريدة (كان مفقوداً في الكنترولر)
        /*********************************************************************************/
        /*                                                                               */
        /*                              Like Tweet                                       */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("user/{userId}/like")]
        public async Task<IActionResult> LikeTweet(string userId, [FromBody] string tweetId)
        {
            var result = await _ir_Twitter_Service.LikeTweetAsync(userId, tweetId);
            return Ok(result);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              Add Member To List                               */
        /*                                                                               */
        /*********************************************************************************/

        // 4. إضافة عضو إلى قائمة (كان مفقوداً في الكنترولر)
        [HttpPost("lists/{listId}/members")]
        public async Task<IActionResult> AddMemberToList(string listId, [FromBody] string userId)
        {
            var result = await _ir_Twitter_Service.AddMemberToListAsync(listId, userId);
            return Ok(result);
        }

        // 5. إضافة تغريدة للعلامات المرجعية (كان مفقوداً في الكنترولر)
        /*********************************************************************************/
        /*                                                                               */
        /*                              Add Bookmark                                     */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("user/{userId}/bookmarks")]
        public async Task<IActionResult> AddBookmark(string userId, [FromBody] string tweetId)
        {
            var result = await _ir_Twitter_Service.AddBookmarkAsync(userId, tweetId);
            return Ok(result);
        }
        /*********************************************************************************/
        /*                                                                               */
        /*                              Delete Tweet                                     */
        /*                                                                               */
        /*********************************************************************************/

        [HttpDelete("tweets/{id}")]
        public async Task<IActionResult> DeleteTweet(string id) => Ok(await _ir_Twitter_Service.DeleteTweetAsync(id));
        /*********************************************************************************/
        /*                                                                               */
        /*                              Retweet                                          */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("users/{userId}/retweet")]
        public async Task<IActionResult> Retweet(string userId, [FromBody] string tweetId) => Ok(await _ir_Twitter_Service.RetweetAsync(userId, tweetId));

        // --- Users Group ---
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetMe                                            */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet("Gme")]
        public async Task<IActionResult> GetMe() => Ok(await _ir_Twitter_Service.GetMyDataAsync());

        // --- Lists Group ---
        /*********************************************************************************/
        /*                                                                               */
        /*                              CreateList                                       */
        /*                                                                               */
        /*********************************************************************************/
        [HttpPost("lists")]
        public async Task<IActionResult> CreateList(string name, string desc) => Ok(await _ir_Twitter_Service.CreateListAsync(name, desc));

        // --- Bookmarks Group ---
        /*********************************************************************************/
        /*                                                                               */
        /*                              GetBookmarks                                     */
        /*                                                                               */
        /*********************************************************************************/
        [HttpGet("users/{userId}/bookmarks")]
        public async Task<IActionResult> GetBookmarks(string userId) => Ok(await _ir_Twitter_Service.GetMyBookmarksAsync(userId));



    }
}
