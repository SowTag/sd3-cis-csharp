namespace cis_csharp.Dtos;

public class VoteDto
{
    public Guid Id { get; set; }
    public Guid IdeaId { get; set; }
    public Guid UserId { get; set; }
    public bool UserVote { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}