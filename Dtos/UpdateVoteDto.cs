using System.ComponentModel.DataAnnotations;

namespace cis_csharp.Dtos;

public class UpdateVoteDto
{
    [Required]
    public bool UserVote { get; set; }
}