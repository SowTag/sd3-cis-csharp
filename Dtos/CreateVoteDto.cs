using System.ComponentModel.DataAnnotations;

namespace cis_csharp.Dtos;

public class CreateVoteDto
{
    [Required]
    public bool UserVote { get; set; } // true = up, false = down
}