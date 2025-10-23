using cis_csharp.Dtos;

namespace cis_csharp.Services;

public interface IIdeaService
{
    Task<(IEnumerable<IdeaListItemDto> Ideas, int TotalCount)> GetAllPaged(Guid topicId, string? status, int page, int pageSize);
    Task<IdeaDetailDto?> GetIdeaById(Guid topicId, Guid id);
    Task<IdeaDetailDto> CreateIdea(Guid topicId, CreateIdeaDto createDto, Guid ownerId);
    Task<IdeaDetailDto?> PatchIdea(Guid topicId, Guid id, PatchIdeaDto patchDto, Guid userId);
    Task<IdeaDetailDto?> UpdateStatus(Guid topicId, Guid id, UpdateIdeaStatusDto statusDto, Guid currentUserId);
    Task<bool> DeleteIdea(Guid topicId, Guid id, Guid currentUserId);
}
