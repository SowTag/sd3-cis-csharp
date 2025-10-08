using System.ComponentModel.DataAnnotations;

namespace cis_csharp.Models;

public class Topic
{
    [Key] public Guid Id { get; set; }

    public Guid OwnerId { get; set; }

    public required string Title { get; set; }

    public required string Description { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public ICollection<Idea> Ideas { get; set; } = new List<Idea>();
}