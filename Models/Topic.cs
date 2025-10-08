using System.ComponentModel.DataAnnotations;

namespace cis_csharp.Model;

public class Topic
{
    [Key] public Guid Id { get; set; }

    public Guid OwnerId { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public ICollection<Idea> Ideas { get; set; } = new List<Idea>();
}