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
}