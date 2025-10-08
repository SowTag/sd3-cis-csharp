using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cis_csharp.Models;

public class Idea
{
    [Key] public Guid Id { get; set; }

    public Guid TopicId { get; set; }

    public Guid OwnerId { get; set; }

    public required string Title { get; set; }

    public required string Description { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public IdeaStatus Status { get; set; }

    [ForeignKey(nameof(TopicId))] public required Topic Topic { get; set; }

    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
}

public enum IdeaStatus
{
    Active,
    Accepted,
    Rejected
}