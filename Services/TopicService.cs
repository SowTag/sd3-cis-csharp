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

    public async Task<(IEnumerable<TopicDto> Topics, int TotalCount)> GetAllPaged(int page, int pageSize)
    {
        var query = context.Topics
            .Where(t => t.DeletedAt == null)
            .OrderByDescending(t => t.CreatedAt);

        var total = await query.CountAsync();

        var topics = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TopicDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();

        return (topics, total);
    }

    public async Task<TopicDto?> UpdateTopic(Guid id, CreateTopicDto updateDto, Guid userId)
    {
        var topic = await context.Topics.FindAsync(id);
        if (topic == null || topic.DeletedAt != null) return null;
        if (topic.OwnerId != userId) throw new UnauthorizedAccessException();

        topic.Title = updateDto.Title;
        topic.Description = updateDto.Description;

        await context.SaveChangesAsync();

        return new TopicDto
        {
            Id = topic.Id,
            Title = topic.Title,
            Description = topic.Description,
            CreatedAt = topic.CreatedAt
        };
    }

    public async Task<TopicDto?> PatchTopic(Guid id, Dictionary<string, object> updates, Guid userId)
    {
        var topic = await context.Topics.FindAsync(id);
        if (topic == null || topic.DeletedAt != null) return null;
        if (topic.OwnerId != userId) throw new UnauthorizedAccessException();

        if (updates.TryGetValue("Title", out var title))
            topic.Title = title.ToString() ?? topic.Title;

        if (updates.TryGetValue("Description", out var desc))
            topic.Description = desc.ToString() ?? topic.Description;

        await context.SaveChangesAsync();

        return new TopicDto
        {
            Id = topic.Id,
            Title = topic.Title,
            Description = topic.Description,
            CreatedAt = topic.CreatedAt
        };
    }

    public async Task<bool> DeleteTopic(Guid id, Guid userId)
    {
        var topic = await context.Topics.FindAsync(id);
        if (topic == null || topic.DeletedAt != null) return false;
        if (topic.OwnerId != userId) throw new UnauthorizedAccessException();

        topic.DeletedAt = DateTimeOffset.UtcNow;
        await context.SaveChangesAsync();
        return true;
    }

}