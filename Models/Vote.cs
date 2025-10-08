using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cis_csharp.Model;

public class Vote
{
    [Key] public Guid Id { get; set; }

    public Guid IdeaId { get; set; }

    public Guid UserId { get; set; }

    public bool UserVote { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    [ForeignKey(nameof(IdeaId))] public Idea Idea { get; set; }
}