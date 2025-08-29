using HackerNewsApi.Models;
using HackerNewsApi.Utils;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace HackerNewsApi.Services
{
    public class HackerNewsService : IHackerNewsService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly ILogger<HackerNewsService> _logger;
        private const string BaseUrl = "https://hacker-news.firebaseio.com/v0";
        private const string NewStoriesKey = "new_stories";
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

        public HackerNewsService(HttpClient httpClient, IMemoryCache cache, ILogger<HackerNewsService> logger)
        {
            _httpClient = httpClient;
            _cache = cache;
            _logger = logger;
        }

        public async Task<PagedResult<Story>> GetNewStoriesAsync(int page = 1, int pageSize = 20, string? searchTerm = null)
        {
            try
            {
                var storyIds = await GetNewStoryIdsAsync();

                // Apply search filter if provided
                var allStories = new List<Story>();
                var batchSize = Math.Min(100, storyIds.Count); // Limit initial batch for performance

                for (int i = 0; i < batchSize; i++)
                {
                    var story = await GetStoryAsync(storyIds[i]);
                    if (story != null)
                    {
                        allStories.Add(story);
                    }
                }

                // Filter by search term
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    allStories = allStories.Where(s =>
                        s.Title?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true)
                        .ToList();
                }

                // Apply pagination
                var totalCount = allStories.Count;
                var paginatedStories = allStories
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return new PagedResult<Story>
                {
                    Items = paginatedStories,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving new stories");
                throw;
            }
        }

        public async Task<Story?> GetStoryAsync(int id)
        {
            var cacheKey = $"story_{id}";

            if (_cache.TryGetValue(cacheKey, out Story? cachedStory))
            {
                return cachedStory;
            }

            try
            {
                var response = await _httpClient.GetStringAsync($"{BaseUrl}/item/{id}.json");
                var story = JsonSerializer.Deserialize<Story>(response, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (story != null)
                {
                    _cache.Set(cacheKey, story, _cacheExpiration);
                }

                return story;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving story {StoryId}", id);
                return null;
            }
        }

        private async Task<List<int>> GetNewStoryIdsAsync()
        {
            if (_cache.TryGetValue(NewStoriesKey, out List<int>? cachedIds))
            {
                return cachedIds ?? [];
            }

            try
            {
                var response = await _httpClient.GetStringAsync($"{BaseUrl}/newstories.json");
                var storyIds = JsonSerializer.Deserialize<List<int>>(response) ?? new List<int>();

                _cache.Set(NewStoriesKey, storyIds, _cacheExpiration);
                return storyIds;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving new story IDs");
                return [];
            }
        }
    }
}
