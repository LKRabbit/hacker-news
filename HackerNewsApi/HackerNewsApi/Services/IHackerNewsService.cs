using HackerNewsApi.Models;
using HackerNewsApi.Utils;

namespace HackerNewsApi.Services
{
    public interface IHackerNewsService
    {
        Task<PagedResult<Story>> GetNewStoriesAsync(int page = 1, int pageSize = 20, string? searchTerm = null);
        Task<Story?> GetStoryAsync(int id);
    }
}
