using cis_csharp.Dtos;

namespace cis_csharp.Services;

public interface ITopicService
{
    Task<IEnumerable<TopicDto>> GetAllTopics();
    Task<TopicDto?> GetTopicById(Guid id);
    Task<TopicDto> CreateTopic(CreateTopicDto createTopicDto, Guid ownerId);
    Task<TopicDto?> UpdateTopic(Guid id, CreateTopicDto updateDto, Guid userId);
    Task<TopicDto?> PatchTopic(Guid id, Dictionary<string, object> updates, Guid userId);
    Task<bool> DeleteTopic(Guid id, Guid userId);
    Task<(IEnumerable<TopicDto> Topics, int TotalCount)> GetAllPaged(int page, int pageSize);

}