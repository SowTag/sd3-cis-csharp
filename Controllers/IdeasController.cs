namespace cis_csharp.Controllers;

using cis_csharp.Dtos;
using cis_csharp.Services;

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Authorize]
[Route("/api/v1/topics/{topicId:guid}/ideas")]
public class IdeasController(IIdeaService ideaService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllPaged(
        Guid topicId,
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var (ideas, total) = await ideaService.GetAllPaged(topicId, status, page, pageSize);
        return Ok(new { total, page, pageSize, ideas });
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<IdeaDetailDto>> GetIdeaById(Guid topicId, Guid id)
    {
        var idea = await ideaService.GetIdeaById(topicId, id);
        if (idea == null) return NotFound();
        return idea;
    }

    // POST /api/v1/topics/{topicId}/ideas
    // Auth. Crea idea y registra OwnerId = current user.
    [HttpPost]
    public async Task<ActionResult<IdeaDetailDto>> CreateIdea(Guid topicId, CreateIdeaDto createDto)
    {
        var currentUserId = Guid.Parse(User.FindFirst("Id")!.Value);
        var idea = await ideaService.CreateIdea(topicId, createDto, currentUserId);
        return CreatedAtAction(nameof(GetIdeaById), new { topicId, id = idea.Id }, idea);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> PatchIdea(Guid topicId, Guid id, PatchIdeaDto patchDto)
    {
        var currentUserId = Guid.Parse(User.FindFirst("Id")!.Value);
        try
        {
            var updated = await ideaService.PatchIdea(topicId, id, patchDto, currentUserId);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid topicId, Guid id, UpdateIdeaStatusDto statusDto)
    {
        var currentUserId = Guid.Parse(User.FindFirst("Id")!.Value);
        try
        {
            var updated = await ideaService.UpdateStatus(topicId, id, statusDto, currentUserId);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteIdea(Guid topicId, Guid id)
    {
        var currentUserId = Guid.Parse(User.FindFirst("Id")!.Value);
        try
        {
            var deleted = await ideaService.DeleteIdea(topicId, id, currentUserId);
            if (!deleted) return NotFound();
            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
