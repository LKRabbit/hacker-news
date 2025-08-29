namespace HackerNewsApi.Models
{
    public class Story
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Url { get; set; }
        public string? By { get; set; }
        public int Score { get; set; }
        public long Time { get; set; }
        public int Descendants { get; set; }
        public string? Type { get; set; }

        public DateTime CreatedAt => DateTimeOffset.FromUnixTimeSeconds(Time).DateTime;
        public bool HasUrl => !string.IsNullOrWhiteSpace(Url);
    }
}
