namespace cis_csharp.Controllers;

using cis_csharp.Dtos;
using cis_csharp.Services;
using cis_csharp.Authentication;

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("/api/v1/topics")]
public class TopicsController(ITopicService topicService) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<TopicDto>> GetAllTopics()
    {
        return await topicService.GetAllTopics();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TopicDto>> GetTopicById(Guid id)
    {
        var topic = await topicService.GetTopicById(id);

        if (topic == null) return NotFound();

        return topic;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<TopicDto>> CreateTopic(CreateTopicDto createTopicDto)
    {
        var nameIdentifier = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (nameIdentifier == null) return Unauthorized();
        var ownerId = Guid.Parse(nameIdentifier);
        var topic = await topicService.CreateTopic(createTopicDto, ownerId);
        return CreatedAtAction(nameof(GetTopicById), new { id = topic.Id }, topic);
    }
}