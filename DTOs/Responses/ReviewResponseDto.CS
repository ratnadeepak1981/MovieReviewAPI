namespace MovieReviewAPI.DTOs.Responses
{
    public class ReviewResponseDto
    {

        public required int Id { get; init; }
        public required int MovieId { get; init; }
        public required string MovieTitle { get; init; } = string.Empty;
        public required string UserName { get; init; } = string.Empty;
        public required string Title { get; init; } = string.Empty;
        public required string Content { get; init; } = string.Empty;
        public required DateTime CreatedAt { get; init; }
        public required DateTime UpdatedAt { get; init; }
    }

}

