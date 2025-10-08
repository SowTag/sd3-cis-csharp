using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cis_csharp.Model;

public class Idea
{
    [Key] public Guid Id { get; set; }

    public Guid TopicId { get; set; }

    public Guid OwnerId { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public IdeaStatus Status { get; set; }

    [ForeignKey(nameof(TopicId))] public Topic Topic { get; set; }

    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
}

public enum IdeaStatus
{
    Active,
    Accepted,
    Rejected
}