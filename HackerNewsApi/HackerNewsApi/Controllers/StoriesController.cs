using HackerNewsApi.Models;
using HackerNewsApi.Services;
using HackerNewsApi.Utils;
using Microsoft.AspNetCore.Mvc;

namespace HackerNewsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoriesController : ControllerBase
    {
        private readonly IHackerNewsService _hackerNewsService;
        private readonly ILogger<StoriesController> _logger;

        public StoriesController(IHackerNewsService hackerNewsService, ILogger<StoriesController> logger)
        {
            _hackerNewsService = hackerNewsService;
            _logger = logger;
        }

        [HttpGet("new")]
        public async Task<ActionResult<PagedResult<Story>>> GetNewStories(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 20;

                var result = await _hackerNewsService.GetNewStoriesAsync(page, pageSize, search);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting new stories");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Story>> GetStory(int id)
        {
            try
            {
                var story = await _hackerNewsService.GetStoryAsync(id);
                if (story == null)
                {
                    return NotFound();
                }
                return Ok(story);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting story {StoryId}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
