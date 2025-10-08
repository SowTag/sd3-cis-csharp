using cis_csharp.Dtos;

namespace cis_csharp.Services;

public interface ITopicService
{
    Task<IEnumerable<TopicDto>> GetAllTopics();
    Task<TopicDto?> GetTopicById(Guid id);
    Task<TopicDto> CreateTopic(CreateTopicDto createTopicDto, Guid ownerId);
}