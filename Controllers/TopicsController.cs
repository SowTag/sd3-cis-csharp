namespace cis_csharp.Controllers;

using cis_csharp.Dtos;
using cis_csharp.Services;
using cis_csharp.Authentication;

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Authorize]
[Route("/api/v1/topics")]
public class TopicsController(ITopicService topicService) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<TopicDto>> GetAllTopics()
    {
        var currentUserId = User.FindFirst("Id")!.Value;
        return await topicService.GetAllTopics();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TopicDto>> GetTopicById(Guid id)
    {
        var currentUserId = User.FindFirst("Id")!.Value;
        var topic = await topicService.GetTopicById(id);

        if (topic == null) return NotFound();

        return topic;
    }

    [HttpPost]
    public async Task<ActionResult<TopicDto>> CreateTopic(CreateTopicDto createTopicDto)
    {
        var currentUserId = User.FindFirst("Id")!.Value;
        var ownerId = Guid.Parse(currentUserId);

        var topic = await topicService.CreateTopic(createTopicDto, ownerId);
        return CreatedAtAction(nameof(GetTopicById), new { id = topic.Id }, topic);
    }

    [HttpGet("paged")]
    public async Task<IActionResult> GetAllPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (topics, total) = await topicService.GetAllPaged(page, pageSize);
        return Ok(new { total, page, pageSize, topics });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateTopic(Guid id, CreateTopicDto updateDto)
    {
        var currentUserId = Guid.Parse(User.FindFirst("Id")!.Value);
        try
        {
            var updated = await topicService.UpdateTopic(id, updateDto, currentUserId);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> PatchTopic(Guid id, [FromBody] Dictionary<string, object> updates)
    {
        var currentUserId = Guid.Parse(User.FindFirst("Id")!.Value);
        try
        {
            var updated = await topicService.PatchTopic(id, updates, currentUserId);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTopic(Guid id)
    {
        var currentUserId = Guid.Parse(User.FindFirst("Id")!.Value);
        try
        {
            var deleted = await topicService.DeleteTopic(id, currentUserId);
            if (!deleted) return NotFound();
            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}