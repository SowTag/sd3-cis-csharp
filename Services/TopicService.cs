using cis_csharp.Data;
using cis_csharp.Dtos;
using cis_csharp.Models;
using Microsoft.EntityFrameworkCore;

namespace cis_csharp.Services;

public class TopicService(MySqlDbContext context) : ITopicService
{
    public async Task<IEnumerable<TopicDto>> GetAllTopics()
    {
        return await context.Topics
            .Select(t => new TopicDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<TopicDto?> GetTopicById(Guid id)
    {
        var topic = await context.Topics.FindAsync(id);

        if (topic == null) return null;

        return new TopicDto
        {
            Id = topic.Id,
            Title = topic.Title,
            Description = topic.Description,
            CreatedAt = topic.CreatedAt
        };
    }

    public async Task<TopicDto> CreateTopic(CreateTopicDto createTopicDto, Guid ownerId)
    {
        var topic = new Topic
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Title = createTopicDto.Title,
            Description = createTopicDto.Description,
            CreatedAt = DateTimeOffset.UtcNow
        };

        context.Topics.Add(topic);
        await context.SaveChangesAsync();

        return new TopicDto
        {
            Id = topic.Id,
            Title = topic.Title,
            Description = topic.Description,
            CreatedAt = topic.CreatedAt
        };
    }
}