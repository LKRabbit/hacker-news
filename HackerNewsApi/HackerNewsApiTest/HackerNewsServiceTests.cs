using HackerNewsApi.Services;
using HackerNewsApi.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using System.Net;
using System.Text.Json;
using Xunit;

namespace HackerNewsApiTest
{
    public class HackerNewsServiceTests
    {
        private readonly Mock<ILogger<HackerNewsService>> _loggerMock;
        private readonly IMemoryCache _memoryCache;
        private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private readonly HttpClient _httpClient;
        private readonly HackerNewsService _service;

        public HackerNewsServiceTests()
        {
            _loggerMock = new Mock<ILogger<HackerNewsService>>();
            _memoryCache = new MemoryCache(new MemoryCacheOptions());
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
            _service = new HackerNewsService(_httpClient, _memoryCache, _loggerMock.Object);
        }

        [Fact]
        public async Task GetStoryAsync_ValidId_ReturnsStory()
        {
            // Arrange
            var storyId = 123;
            var expectedStory = new Story
            {
                Id = storyId,
                Title = "Test Story",
                Url = "https://example.com",
                By = "testuser",
                Score = 100,
                Time = 1640995200 // 2022-01-01
            };

            var jsonResponse = JsonSerializer.Serialize(expectedStory);

            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(jsonResponse)
                });

            // Act
            var result = await _service.GetStoryAsync(storyId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedStory.Id, result.Id);
            Assert.Equal(expectedStory.Title, result.Title);
            Assert.Equal(expectedStory.Url, result.Url);
            Assert.True(result.HasUrl);
        }

        [Fact]
        public async Task GetStoryAsync_InvalidId_ReturnsNull()
        {
            // Arrange
            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new HttpRequestException("Not found"));

            // Act
            var result = await _service.GetStoryAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetNewStoriesAsync_ValidRequest_ReturnsPagedResult()
        {
            // Arrange
            var storyIds = new List<int> { 1, 2, 3, 4, 5 };
            var stories = storyIds.Select(id => new Story
            {
                Id = id,
                Title = $"Story {id}",
                Url = $"https://example.com/{id}",
                By = "testuser",
                Score = id * 10,
                Time = 1640995200
            }).ToList();

            // Setup story IDs response
            _httpMessageHandlerMock
                .Protected()
                .SetupSequence<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri!.ToString().Contains("newstories")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonSerializer.Serialize(storyIds))
                });

            // Setup individual story responses
            foreach (var story in stories)
            {
                _httpMessageHandlerMock
                    .Protected()
                    .Setup<Task<HttpResponseMessage>>(
                        "SendAsync",
                        ItExpr.Is<HttpRequestMessage>(req => req.RequestUri!.ToString().Contains($"item/{story.Id}")),
                        ItExpr.IsAny<CancellationToken>())
                    .ReturnsAsync(new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new StringContent(JsonSerializer.Serialize(story))
                    });
            }

            // Act
            var result = await _service.GetNewStoriesAsync(1, 3);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Items.Count);
            Assert.Equal(1, result.Page);
            Assert.Equal(3, result.PageSize);
            Assert.True(result.HasNextPage);
        }

        [Fact]
        public async Task GetNewStoriesAsync_WithSearchTerm_FiltersResults()
        {
            // Arrange
            var storyIds = new List<int> { 1, 2 };
            var stories = new List<Story>
            {
                new Story { Id = 1, Title = "Angular Tutorial", Url = "https://example.com/1" },
                new Story { Id = 2, Title = "React Guide", Url = "https://example.com/2" }
            };

            // Setup responses
            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri!.ToString().Contains("newstories")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonSerializer.Serialize(storyIds))
                });

            foreach (var story in stories)
            {
                _httpMessageHandlerMock
                    .Protected()
                    .Setup<Task<HttpResponseMessage>>(
                        "SendAsync",
                        ItExpr.Is<HttpRequestMessage>(req => req.RequestUri!.ToString().Contains($"item/{story.Id}")),
                        ItExpr.IsAny<CancellationToken>())
                    .ReturnsAsync(new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new StringContent(JsonSerializer.Serialize(story))
                    });
            }

            // Act
            var result = await _service.GetNewStoriesAsync(1, 10, "Angular");

            // Assert
            Assert.NotNull(result);
            Assert.Single(result.Items);
            Assert.Equal("Angular Tutorial", result.Items.First().Title);
        }

        public void Dispose()
        {
            _httpClient.Dispose();
            _memoryCache.Dispose();
        }
    }
}