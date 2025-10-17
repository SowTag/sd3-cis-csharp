namespace cis_csharp.Tests.Services;

using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

using cis_csharp.Data;
using cis_csharp.Dtos;
using cis_csharp.Models;
using cis_csharp.Services;

public class TopicServiceTests : IDisposable
{
    private readonly MySqlDbContext _context;
    private readonly TopicService _topicService;

    public TopicServiceTests()
    {
        var options = new DbContextOptionsBuilder<MySqlDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new MySqlDbContext(options);
        _topicService = new TopicService(_context);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    #region GetAllTopics Tests

    [Fact]
    public async Task GetAllTopics_ShouldReturnAllTopics_WhenTopicsExist()
    {
        // Arrange
        var topics = new List<Topic>
        {
            new Topic { Id = Guid.NewGuid(), Title = "Topic 1", Description = "Description 1" },
            new Topic { Id = Guid.NewGuid(), Title = "Topic 2", Description = "Description 2" },
            new Topic { Id = Guid.NewGuid(), Title = "Topic 3", Description = "Description 3" }
        };

        await _context.Topics.AddRangeAsync(topics);
        await _context.SaveChangesAsync();

        // Act
        var result = await _topicService.GetAllTopics();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().BeAssignableTo<IEnumerable<TopicDto>>();
    }

    [Fact]
    public async Task GetAllTopics_ShouldReturnEmptyList_WhenNoTopicsExist()
    {
        // Arrange - nothing into context

        // Act
        var result = await _topicService.GetAllTopics();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    #endregion

    #region GetTopicById Tests

    [Fact]
    public async Task GetTopicById_ShouldReturnTopic_WhenTopicExists()
    {
        // Arrange
        var topicId = Guid.NewGuid();
        var topic = new Topic
        {
            Id = topicId,
            Title = "Test Topic",
            Description = "Test Description"
        };

        await _context.Topics.AddAsync(topic);
        await _context.SaveChangesAsync();

        // Act
        var result = await _topicService.GetTopicById(topicId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<TopicDto>();
        result!.Id.Should().Be(topicId);
    }

    [Fact]
    public async Task GetTopicById_ShouldReturnNull_WhenTopicDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _topicService.GetTopicById(nonExistentId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetTopicById_ShouldReturnNull_WhenIdIsEmpty()
    {
        // Arrange
        var emptyId = Guid.Empty;

        // Act
        var result = await _topicService.GetTopicById(emptyId);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region CreateTopic Tests

    [Fact]
    public async Task CreateTopic_ShouldCreateAndReturnTopic_WhenValidDataProvided()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var createDto = new CreateTopicDto
        {
            Title = "New Topic",
            Description = "New Description"
        };

        // Act
        var result = await _topicService.CreateTopic(createDto, ownerId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<TopicDto>();
        result.Title.Should().Be(createDto.Title);
        result.Description.Should().Be(createDto.Description);

        // Verificar que se guardó en la base de datos
        var savedTopic = await _context.Topics.FindAsync(result.Id);
        savedTopic.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateTopic_ShouldAssignOwnerId_WhenCreatingTopic()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var createDto = new CreateTopicDto
        {
            Title = "New Topic",
            Description = "New Description"
        };

        // Act
        var result = await _topicService.CreateTopic(createDto, ownerId);

        // Assert
        var savedTopic = await _context.Topics.FindAsync(result.Id);
        savedTopic.Should().NotBeNull();
        savedTopic!.OwnerId.Should().Be(ownerId);
    }

    [Fact]
    public async Task CreateTopic_ShouldGenerateNewId_WhenCreatingTopic()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var createDto = new CreateTopicDto
        {
            Title = "New Topic",
            Description = "New Description"
        };

        // Act
        var result = await _topicService.CreateTopic(createDto, ownerId);

        // Assert
        result.Id.Should().NotBe(Guid.Empty);
    }

    #endregion
}