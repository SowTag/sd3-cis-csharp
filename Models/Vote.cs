using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cis_csharp.Models;

public class Vote
{
    [Key] public Guid Id { get; set; }

    public Guid IdeaId { get; set; }

    public Guid UserId { get; set; }

    public bool UserVote { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    [ForeignKey(nameof(IdeaId))] public required Idea Idea { get; set; }
}