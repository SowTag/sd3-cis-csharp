using cis_csharp.Data;
using cis_csharp.Dtos;
using cis_csharp.Models;
using Microsoft.EntityFrameworkCore;

namespace cis_csharp.Services;

public class IdeaService(MySqlDbContext context) : IIdeaService
{
    private static IQueryable<Idea> BaseQuery(MySqlDbContext ctx)
        => ctx.Ideas.AsQueryable();

    private static IdeaListItemDto ToListItem(Idea i) => new()
    {
        Id = i.Id,
        TopicId = i.TopicId,
        OwnerId = i.OwnerId,
        Title = i.Title,
        Description = i.Description,
        Status = i.Status,
        CreatedAt = i.CreatedAt
    };

    private static IdeaDetailDto ToDetail(Idea i, int voteCount) => new()
    {
        Id = i.Id,
        TopicId = i.TopicId,
        OwnerId = i.OwnerId,
        Title = i.Title,
        Description = i.Description,
        Status = i.Status,
        CreatedAt = i.CreatedAt,
        VoteCount = voteCount
    };

    private static bool TryParseStatus(string? status, out IdeaStatus parsed)
    {
        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<IdeaStatus>(status, ignoreCase: true, out var val))
        {
            parsed = val;
            return true;
        }
        parsed = default;
        return false;
    }

    private async Task<Guid?> GetTopicOwner(Guid topicId)
        => await context.Topics
                        .Where(t => t.Id == topicId)
                        .Select(t => t.OwnerId)
                        .FirstOrDefaultAsync();

    private async Task<int> GetVoteCount(Guid ideaId)
        => await context.Votes.CountAsync(v => v.IdeaId == ideaId);

    public async Task<(IEnumerable<IdeaListItemDto> Ideas, int TotalCount)> GetAllPaged(Guid topicId, string? status, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var q = BaseQuery(context)
            .AsNoTracking()
            .Where(i => i.TopicId == topicId);

        if (TryParseStatus(status, out var st))
            q = q.Where(i => i.Status == st);

        var total = await q.CountAsync();

        var items = await q.OrderByDescending(i => i.CreatedAt)
                           .Skip((page - 1) * pageSize)
                           .Take(pageSize)
                           .Select(i => new IdeaListItemDto
                           {
                               Id = i.Id,
                               TopicId = i.TopicId,
                               OwnerId = i.OwnerId,
                               Title = i.Title,
                               Description = i.Description,
                               Status = i.Status,
                               CreatedAt = i.CreatedAt
                           })
                           .ToListAsync();

        return (items, total);
    }

    public async Task<IdeaDetailDto?> GetIdeaById(Guid topicId, Guid id)
    {
        var idea = await BaseQuery(context)
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id && i.TopicId == topicId);

        if (idea == null) return null;

        var votes = await GetVoteCount(id);
        return ToDetail(idea, votes);
    }

    public async Task<IdeaDetailDto> CreateIdea(Guid topicId, CreateIdeaDto createDto, Guid ownerId)
    {
        var topicExists = await context.Topics.AnyAsync(t => t.Id == topicId);
        if (!topicExists) throw new InvalidOperationException("Topic not found.");

        var now = DateTimeOffset.UtcNow;

        var idea = new Idea
        {
            Id = Guid.NewGuid(),
            TopicId = topicId,
            OwnerId = ownerId,
            Title = createDto.Title,
            Description = createDto.Description,
            CreatedAt = now,
            Status = IdeaStatus.Active,
            Topic = null!
        };

        context.Ideas.Add(idea);
        await context.SaveChangesAsync();

        return ToDetail(idea, 0);
    }

    public async Task<IdeaDetailDto?> PatchIdea(Guid topicId, Guid id, PatchIdeaDto patchDto, Guid userId)
    {
        var idea = await context.Ideas.FirstOrDefaultAsync(i => i.Id == id && i.TopicId == topicId);
        if (idea == null) return null;

        if (idea.OwnerId != userId) throw new UnauthorizedAccessException();

        var votes = await GetVoteCount(id);
        if (votes > 0)
            throw new InvalidOperationException("Idea cannot be edited after receiving votes");

        if (patchDto.Title is not null) idea.Title = patchDto.Title;
        if (patchDto.Description is not null) idea.Description = patchDto.Description;

        await context.SaveChangesAsync();

        return ToDetail(idea, votes);
    }

    public async Task<IdeaDetailDto?> UpdateStatus(Guid topicId, Guid id, UpdateIdeaStatusDto statusDto, Guid currentUserId)
    {
        var topicOwnerId = await GetTopicOwner(topicId);
        if (topicOwnerId == Guid.Empty) return null;
        if (topicOwnerId != currentUserId) throw new UnauthorizedAccessException();

        var idea = await context.Ideas.FirstOrDefaultAsync(i => i.Id == id && i.TopicId == topicId);
        if (idea == null) return null;

        idea.Status = statusDto.Status;
        await context.SaveChangesAsync();

        var votes = await GetVoteCount(id);
        return ToDetail(idea, votes);
    }

    public async Task<bool> DeleteIdea(Guid topicId, Guid id, Guid currentUserId)
    {
        var topicOwnerId = await GetTopicOwner(topicId);
        if (topicOwnerId == Guid.Empty) return false;
        if (topicOwnerId != currentUserId) throw new UnauthorizedAccessException();

        var idea = await context.Ideas.FirstOrDefaultAsync(i => i.Id == id && i.TopicId == topicId);
        if (idea == null) return false;

        context.Ideas.Remove(idea);
        await context.SaveChangesAsync();
        return true;
    }
}
