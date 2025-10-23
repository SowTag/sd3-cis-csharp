namespace cis_csharp.Dtos;

public class VoteCountDto
{
    public int Total { get; set; }
    public int Ups { get; set; }     // UserVote == true
    public int Downs { get; set; }   // UserVote == false
}