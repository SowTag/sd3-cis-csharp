using cis_csharp.Dtos;
using cis_csharp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cis_csharp.Controllers;

[ApiController]
[Route("/api/v1/topics/{topicId:guid}/ideas/{ideaId:guid}/votes")]
public class VotesController(IVoteService voteService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<VoteCountDto>> GetCounts(Guid topicId, Guid ideaId)
    {
        try
        {
            var counts = await voteService.GetCountsAsync(topicId, ideaId);
            return Ok(counts);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new ProblemDetails { Title = "Idea not found in topic" });
        }
    }
    
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<VoteDto>> Post(Guid topicId, Guid ideaId, CreateVoteDto dto)
    {
        var userId = Guid.Parse(User.FindFirst("Id")!.Value);
        try
        {
            var created = await voteService.CreateAsync(topicId, ideaId, userId, dto.UserVote);
            var location = $"/api/v1/topics/{topicId}/ideas/{ideaId}/votes/@me";
            return Created(location, created);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new ProblemDetails { Title = "Idea not found in topic" });
        }
        catch (InvalidOperationException)
        {
            return Conflict(new ProblemDetails { Title = "Vote already exists" });
        }
    }
    
    [HttpPut("@me")]
    [Authorize]
    public async Task<ActionResult<VoteDto>> PutMine(Guid topicId, Guid ideaId, UpdateVoteDto dto)
    {
        var userId = Guid.Parse(User.FindFirst("Id")!.Value);
        try
        {
            var updated = await voteService.UpdateMineAsync(topicId, ideaId, userId, dto.UserVote);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            var title = ex.Message.Contains("Idea") ? "Idea not found in topic" : "Vote not found";
            return NotFound(new ProblemDetails { Title = title });
        }
    }
    
    [HttpDelete("@me")]
    [Authorize]
    public async Task<IActionResult> DeleteMine(Guid topicId, Guid ideaId)
    {
        var userId = Guid.Parse(User.FindFirst("Id")!.Value);
        try
        {
            var deleted = await voteService.DeleteMineAsync(topicId, ideaId, userId);
            return deleted ? NoContent() : NotFound(new ProblemDetails { Title = "Vote not found" });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new ProblemDetails { Title = "Idea not found in topic" });
        }
    }
}
