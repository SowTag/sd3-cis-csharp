namespace cis_csharp.Tests.Controllers;

using Moq;
using Xunit;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

using cis_csharp.Controllers;
using cis_csharp.Services;
using cis_csharp.Dtos;

public class TopicsControllerTests
{
    private readonly Mock<ITopicService> _mockTopicService;
    private readonly TopicsController _controller;
    private const string TEST_USER_ID = "550e8400-e29b-41d4-a716-446655440000";

    public TopicsControllerTests()
    {
        _mockTopicService = new Mock<ITopicService>();
        _controller = new TopicsController(_mockTopicService.Object);
    }

    private void SetupAuthenticatedUser(string userId)
    {
        var claims = new List<Claim>
        {
            new Claim("Id", userId) // ⚠️ CAMBIO: usar "Id" en vez de ClaimTypes.NameIdentifier
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext
        {
            User = claimsPrincipal
        };

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [Fact]
    public async Task GetAllTopics_WithAuthenticatedUser_ShouldReturnAllTopics()
    {
        // Arrange
        SetupAuthenticatedUser(TEST_USER_ID);
        var expectedTopics = new List<TopicDto>
        {
            new TopicDto { Id = Guid.NewGuid(), Title = "Topic 1", Description = "Description 1" },
            new TopicDto { Id = Guid.NewGuid(), Title = "Topic 2", Description = "Description 2" }
        };
        _mockTopicService.Setup(s => s.GetAllTopics()).ReturnsAsync(expectedTopics);

        // Act
        var result = await _controller.GetAllTopics();

        // Assert
        result.Should().BeEquivalentTo(expectedTopics);
        _mockTopicService.Verify(s => s.GetAllTopics(), Times.Once);
    }

    [Fact]
    public async Task GetTopicById_WithValidId_ShouldReturnTopic()
    {
        // Arrange
        SetupAuthenticatedUser(TEST_USER_ID);
        var topicId = Guid.NewGuid();
        var expectedTopic = new TopicDto
        {
            Id = topicId,
            Title = "Test Topic",
            Description = "Test Description"
        };
        _mockTopicService.Setup(s => s.GetTopicById(topicId)).ReturnsAsync(expectedTopic);

        // Act
        var result = await _controller.GetTopicById(topicId);

        // Assert
        // Check the Value property instead of Result
        result.Value.Should().BeEquivalentTo(expectedTopic);
        _mockTopicService.Verify(s => s.GetTopicById(topicId), Times.Once);
    }

    [Fact]
    public async Task GetTopicById_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        SetupAuthenticatedUser(TEST_USER_ID);
        var topicId = Guid.NewGuid();
        _mockTopicService.Setup(s => s.GetTopicById(topicId)).ReturnsAsync((TopicDto?)null);

        // Act
        var result = await _controller.GetTopicById(topicId);

        // Assert
        result.Result.Should().BeOfType<NotFoundResult>();
        _mockTopicService.Verify(s => s.GetTopicById(topicId), Times.Once);
    }

    [Fact]
    public async Task CreateTopic_WithAuthenticatedUser_ShouldReturnCreatedTopic()
    {
        // Arrange
        var userId = Guid.Parse(TEST_USER_ID);
        SetupAuthenticatedUser(TEST_USER_ID);

        var createDto = new CreateTopicDto
        {
            Title = "New Topic",
            Description = "New Description"
        };
        var createdTopic = new TopicDto
        {
            Id = Guid.NewGuid(),
            Title = createDto.Title,
            Description = createDto.Description
        };
        _mockTopicService
            .Setup(s => s.CreateTopic(createDto, userId))
            .ReturnsAsync(createdTopic);

        // Act
        var result = await _controller.CreateTopic(createDto);

        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult!.ActionName.Should().Be(nameof(TopicsController.GetTopicById));
        createdResult.RouteValues!["id"].Should().Be(createdTopic.Id);
        createdResult.Value.Should().BeEquivalentTo(createdTopic);
        _mockTopicService.Verify(s => s.CreateTopic(createDto, userId), Times.Once);
    }

    [Fact]
    public async Task UpdateTopic_WithValidId_ShouldReturnUpdatedTopic()
    {
        // Arrange
        SetupAuthenticatedUser(TEST_USER_ID);
        var topicId = Guid.NewGuid();
        var updateDto = new CreateTopicDto
        {
            Title = "Updated Title",
            Description = "Updated Description"
        };
        var updatedTopic = new TopicDto
        {
            Id = topicId,
            Title = updateDto.Title,
            Description = updateDto.Description
        };

        _mockTopicService.Setup(s => s.UpdateTopic(topicId, updateDto, Guid.Parse(TEST_USER_ID)))
            .ReturnsAsync(updatedTopic);

        // Act
        var result = await _controller.UpdateTopic(topicId, updateDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        okResult.Value.Should().BeEquivalentTo(updatedTopic);
        _mockTopicService.Verify(s => s.UpdateTopic(topicId, updateDto, Guid.Parse(TEST_USER_ID)), Times.Once);
    }

    [Fact]
    public async Task UpdateTopic_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        SetupAuthenticatedUser(TEST_USER_ID);
        var topicId = Guid.NewGuid();
        var updateDto = new CreateTopicDto
        {
            Title = "Invalid Update",
            Description = "Invalid"
        };

        _mockTopicService.Setup(s => s.UpdateTopic(topicId, updateDto, Guid.Parse(TEST_USER_ID)))
            .ReturnsAsync((TopicDto?)null);

        // Act
        var result = await _controller.UpdateTopic(topicId, updateDto);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        _mockTopicService.Verify(s => s.UpdateTopic(topicId, updateDto, Guid.Parse(TEST_USER_ID)), Times.Once);
    }

    [Fact]
    public async Task DeleteTopic_WithValidId_ShouldReturnNoContent()
    {
        // Arrange
        SetupAuthenticatedUser(TEST_USER_ID);
        var topicId = Guid.NewGuid();
        _mockTopicService.Setup(s => s.DeleteTopic(topicId, Guid.Parse(TEST_USER_ID))).ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteTopic(topicId);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockTopicService.Verify(s => s.DeleteTopic(topicId, Guid.Parse(TEST_USER_ID)), Times.Once);
    }

    [Fact]
    public async Task DeleteTopic_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        SetupAuthenticatedUser(TEST_USER_ID);
        var topicId = Guid.NewGuid();
        _mockTopicService.Setup(s => s.DeleteTopic(topicId, Guid.Parse(TEST_USER_ID))).ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteTopic(topicId);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        _mockTopicService.Verify(s => s.DeleteTopic(topicId, Guid.Parse(TEST_USER_ID)), Times.Once);
    }

    [Fact]
    public async Task GetAllPaged_ShouldReturnPaginatedResult()
    {
        // Arrange
        SetupAuthenticatedUser(TEST_USER_ID);
        var page = 1;
        var pageSize = 2;

        var topics = new List<TopicDto>
        {
            new TopicDto { Id = Guid.NewGuid(), Title = "Paged Topic 1", Description = "Description 1" },
            new TopicDto { Id = Guid.NewGuid(), Title = "Paged Topic 2", Description = "Description 2" }
        };

        _mockTopicService.Setup(s => s.GetAllPaged(page, pageSize))
            .ReturnsAsync((topics, topics.Count));

        // Act
        var result = await _controller.GetAllPaged(page, pageSize) as OkObjectResult;

        // Assert
        result.Should().NotBeNull();
        var response = result!.Value as dynamic;
        ((IEnumerable<TopicDto>)response.topics).Should().BeEquivalentTo(topics);
        _mockTopicService.Verify(s => s.GetAllPaged(page, pageSize), Times.Once);
    }
}