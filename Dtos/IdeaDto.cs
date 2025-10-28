using System.ComponentModel.DataAnnotations;
using cis_csharp.Models;

namespace cis_csharp.Dtos;

public class IdeaListItemDto
{
    public Guid Id { get; set; }
    public Guid TopicId { get; set; }
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public IdeaStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class IdeaDetailDto : IdeaListItemDto
{
    public int VoteCount { get; set; }
}

public class CreateIdeaDto
{
    [Required, MaxLength(140)]
    public string Title { get; set; } = "";

    [Required, MaxLength(4000)]
    public string Description { get; set; } = "";
}

public class PatchIdeaDto
{
    [MaxLength(140)]
    public string? Title { get; set; }

    [MaxLength(4000)]
    public string? Description { get; set; }
}

public class UpdateIdeaStatusDto
{
    [Required]
    public IdeaStatus Status { get; set; }
}
