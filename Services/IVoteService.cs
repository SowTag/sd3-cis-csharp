using cis_csharp.Dtos;

namespace cis_csharp.Services;

public interface IVoteService
{
    Task<VoteCountDto> GetCountsAsync(Guid topicId, Guid ideaId);
    Task<VoteDto> CreateAsync(Guid topicId, Guid ideaId, Guid userId, bool value);
    Task<VoteDto> UpdateMineAsync(Guid topicId, Guid ideaId, Guid userId, bool value);
    Task<bool> DeleteMineAsync(Guid topicId, Guid ideaId, Guid userId);
}