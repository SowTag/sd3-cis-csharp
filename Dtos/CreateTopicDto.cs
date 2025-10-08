using System.ComponentModel.DataAnnotations;

namespace cis_csharp.Dtos;

public class CreateTopicDto
{
    [Required] public required string Title { get; set; }

    [Required] public required string Description { get; set; }
}