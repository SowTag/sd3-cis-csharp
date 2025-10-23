using cis_csharp.Data;
using cis_csharp.Dtos;
using cis_csharp.Models;
using Microsoft.EntityFrameworkCore;

namespace cis_csharp.Services;

public class VoteService(MySqlDbContext db) : IVoteService
{
    private async Task<Idea?> LoadIdeaInTopic(Guid topicId, Guid ideaId, bool withTopic = false)
    {
        var query = db.Ideas.AsQueryable();
        
        if (withTopic)
            query = query.Include(i => i.Topic);

        return await query.FirstOrDefaultAsync(i => i.Id == ideaId && i.TopicId == topicId);
    }

    public async Task<VoteCountDto> GetCountsAsync(Guid topicId, Guid ideaId)
    {
        var idea = await LoadIdeaInTopic(topicId, ideaId);
        if (idea is null) throw new KeyNotFoundException("Idea not found in topic");

        var q = db.Votes.AsNoTracking().Where(v => v.IdeaId == ideaId);
        var ups = await q.CountAsync(v => v.UserVote);
        var downs = await q.CountAsync(v => !v.UserVote);

        return new VoteCountDto { Total = ups + downs, Ups = ups, Downs = downs };
    }

    public async Task<VoteDto> CreateAsync(Guid topicId, Guid ideaId, Guid userId, bool value)
    {
        var idea = await LoadIdeaInTopic(topicId, ideaId, withTopic: true);
        if (idea is null) throw new KeyNotFoundException("Idea not found in topic");
        
        var already = await db.Votes.AnyAsync(v => v.IdeaId == ideaId && v.UserId == userId);
        if (already) throw new InvalidOperationException("Vote already exists");
        
        var vote = new Vote
        {
            Id = Guid.NewGuid(),
            IdeaId = idea.Id,
            UserId = userId,
            UserVote = value,
            CreatedAt = DateTimeOffset.UtcNow,
            Idea = idea 
        };

        db.Attach(idea);

        db.Votes.Add(vote);
        await db.SaveChangesAsync();

        return new VoteDto
        {
            Id = vote.Id,
            IdeaId = vote.IdeaId,
            UserId = vote.UserId,
            UserVote = vote.UserVote,
            CreatedAt = vote.CreatedAt
        };
    }

    public async Task<VoteDto> UpdateMineAsync(Guid topicId, Guid ideaId, Guid userId, bool value)
    {
        var idea = await LoadIdeaInTopic(topicId, ideaId);
        if (idea is null) throw new KeyNotFoundException("Idea not found in topic");

        var vote = await db.Votes.FirstOrDefaultAsync(v => v.IdeaId == ideaId && v.UserId == userId);
        if (vote == null) throw new KeyNotFoundException("Vote not found");

        vote.UserVote = value;
        await db.SaveChangesAsync();

        return new VoteDto
        {
            Id = vote.Id,
            IdeaId = vote.IdeaId,
            UserId = vote.UserId,
            UserVote = vote.UserVote,
            CreatedAt = vote.CreatedAt
        };
    }

    public async Task<bool> DeleteMineAsync(Guid topicId, Guid ideaId, Guid userId)
    {
        var idea = await LoadIdeaInTopic(topicId, ideaId);
        if (idea is null) throw new KeyNotFoundException("Idea not found in topic");

        var vote = await db.Votes.FirstOrDefaultAsync(v => v.IdeaId == ideaId && v.UserId == userId);
        if (vote == null) return false;

        db.Votes.Remove(vote);
        await db.SaveChangesAsync();
        return true;
    }
}
