namespace cis_csharp.Tests.Controllers

{
    using System.Security.Claims;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Moq;
    using Xunit;
    using IdeaStatus = Models.IdeaStatus;
    using FluentAssertions;

    using cis_csharp.Controllers;
    using cis_csharp.Services;
    using cis_csharp.Dtos;

    public class IdeasControllerTests
    {
        private readonly Mock<IIdeaService> _mockIdeaService;
        private readonly IdeasController _controller;
        private const string TEST_USER_ID = "550e8400-e29b-41d4-a716-446655440000";

        public IdeasControllerTests()
        {
            _mockIdeaService = new Mock<IIdeaService>();
            _controller = new IdeasController(_mockIdeaService.Object);
        }

        private void SetupAuthenticatedUser(string userId = TEST_USER_ID)
        {
            var claims = new List<Claim> { new Claim("Id", userId) };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
            _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        }

        [Fact]
        public async Task GetAllPaged_ShouldReturnOk_WithPaginationEnvelope()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var ideas = new List<IdeaDetailDto>
            {
                new() { Id = Guid.NewGuid(), Title = "Idea 1", Description = "Desc 1" },
                new() { Id = Guid.NewGuid(), Title = "Idea 2", Description = "Desc 2" }
            };
            _mockIdeaService.Setup(s => s.GetAllPaged(topicId, null, 1, 10))
                .ReturnsAsync((ideas, ideas.Count));

            // Act
            var result = await _controller.GetAllPaged(topicId) as OkObjectResult;

            // Assert
            result.Should().NotBeNull();
            dynamic payload = result!.Value!;
            ((int)payload.total).Should().Be(2);
            ((int)payload.page).Should().Be(1);
            ((int)payload.pageSize).Should().Be(10);
            ((IEnumerable<IdeaDetailDto>)payload.ideas).Should().BeEquivalentTo(ideas);
            _mockIdeaService.Verify(s => s.GetAllPaged(topicId, null, 1, 10), Times.Once);
        }

        [Fact]
        public async Task GetAllPaged_WithStatusAndPaging_ShouldPassParamsToService()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var status = "Approved";
            var page = 3;
            var pageSize = 5;
            var ideas = new List<IdeaDetailDto>();
            _mockIdeaService.Setup(s => s.GetAllPaged(topicId, status, page, pageSize))
                .ReturnsAsync((ideas, 0));

            // Act
            var result = await _controller.GetAllPaged(topicId, status, page, pageSize) as OkObjectResult;

            // Assert
            result.Should().NotBeNull();
            dynamic payload = result!.Value!;
            ((int)payload.total).Should().Be(0);
            ((IEnumerable<IdeaDetailDto>)payload.ideas).Should().BeEmpty();
            _mockIdeaService.Verify(s => s.GetAllPaged(topicId, status, page, pageSize), Times.Once);
        }

        [Fact]
        public async Task GetAllPaged_WhenNoIdeas_ShouldReturnEmptyList()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            _mockIdeaService.Setup(s => s.GetAllPaged(topicId, null, 1, 10))
                .ReturnsAsync((new List<IdeaDetailDto>(), 0));

            // Act
            var result = await _controller.GetAllPaged(topicId) as OkObjectResult;

            // Assert
            result.Should().NotBeNull();
            dynamic payload = result!.Value!;
            ((int)payload.total).Should().Be(0);
            ((IEnumerable<IdeaDetailDto>)payload.ideas).Should().BeEmpty();
        }

        [Fact]
        public async Task GetIdeaById_WithValidId_ShouldReturnIdea()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();
            var expected = new IdeaDetailDto { Id = id, Title = "Test", Description = "Desc" };
            _mockIdeaService.Setup(s => s.GetIdeaById(topicId, id)).ReturnsAsync(expected);

            // Act
            var result = await _controller.GetIdeaById(topicId, id);

            // Assert
            result.Value.Should().BeEquivalentTo(expected);
            _mockIdeaService.Verify(s => s.GetIdeaById(topicId, id), Times.Once);
        }

        [Fact]
        public async Task GetIdeaById_WhenNotFound_ShouldReturnNotFound()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();
            _mockIdeaService.Setup(s => s.GetIdeaById(topicId, id)).ReturnsAsync((IdeaDetailDto?)null);

            // Act
            var result = await _controller.GetIdeaById(topicId, id);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task GetIdeaById_ShouldCallServiceWithTopicAndIdea()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();
            _mockIdeaService.Setup(s => s.GetIdeaById(topicId, id)).ReturnsAsync(new IdeaDetailDto { Id = id });

            // Act
            _ = await _controller.GetIdeaById(topicId, id);

            // Assert
            _mockIdeaService.Verify(s => s.GetIdeaById(topicId, id), Times.Once);
        }

        [Fact]
        public async Task CreateIdea_WithAuthenticatedUser_ShouldReturnCreated()
        {
            // Arrange
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var createDto = new CreateIdeaDto { Title = "New", Description = "New Desc" };
            var created = new IdeaDetailDto { Id = Guid.NewGuid(), Title = createDto.Title, Description = createDto.Description };

            _mockIdeaService.Setup(s => s.CreateIdea(topicId, createDto, Guid.Parse(TEST_USER_ID)))
                .ReturnsAsync(created);

            // Act
            var result = await _controller.CreateIdea(topicId, createDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            createdResult.ActionName.Should().Be(nameof(IdeasController.GetIdeaById));
            createdResult.RouteValues!["topicId"].Should().Be(topicId);
            createdResult.RouteValues!["id"].Should().Be(created.Id);
            createdResult.Value.Should().BeEquivalentTo(created);
        }

        [Fact]
        public async Task CreateIdea_ShouldPassCurrentUserIdToService()
        {
            // Arrange
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var createDto = new CreateIdeaDto { Title = "T", Description = "D" };

            _mockIdeaService
                .Setup(s => s.CreateIdea(topicId, createDto, Guid.Parse(TEST_USER_ID)))
                .ReturnsAsync(new IdeaDetailDto { Id = Guid.NewGuid() });

            // Act
            _ = await _controller.CreateIdea(topicId, createDto);

            // Assert
            _mockIdeaService.Verify(s => s.CreateIdea(topicId, createDto, Guid.Parse(TEST_USER_ID)), Times.Once);
        }

        [Fact]
        public async Task CreateIdea_WhenServiceReturnsIdea_ShouldReturn201()
        {
            // Arrange
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var createDto = new CreateIdeaDto { Title = "X", Description = "Y" };
            var created = new IdeaDetailDto { Id = Guid.NewGuid() };

            _mockIdeaService.Setup(s => s.CreateIdea(topicId, createDto, Guid.Parse(TEST_USER_ID)))
                .ReturnsAsync(created);

            // Act
            var result = await _controller.CreateIdea(topicId, createDto);

            // Assert
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        [Fact]
        public async Task PatchIdea_WhenSuccess_ShouldReturnOkWithUpdated()
        {
            // Arrange
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();
            var patch = new PatchIdeaDto { Title = "Upd" };
            var updated = new IdeaDetailDto { Id = id, Title = "Upd" };

            _mockIdeaService.Setup(s => s.PatchIdea(topicId, id, patch, Guid.Parse(TEST_USER_ID)))
                .ReturnsAsync(updated);

            // Act
            var result = await _controller.PatchIdea(topicId, id, patch);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            ok.Value.Should().BeEquivalentTo(updated);
        }

        [Fact]
        public async Task PatchIdea_WhenNotFound_ShouldReturnNotFound()
        {
            // Arrange
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();
            var patch = new PatchIdeaDto { Description = "x" };

            _mockIdeaService.Setup(s => s.PatchIdea(topicId, id, patch, Guid.Parse(TEST_USER_ID)))
                .ReturnsAsync((IdeaDetailDto?)null);

            // Act
            var result = await _controller.PatchIdea(topicId, id, patch);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task PatchIdea_WhenUnauthorized_ShouldReturnForbid()
        {
            // Arrange
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();
            var patch = new PatchIdeaDto();

            _mockIdeaService.Setup(s => s.PatchIdea(topicId, id, patch, Guid.Parse(TEST_USER_ID)))
                .ThrowsAsync(new UnauthorizedAccessException());

            // Act
            var result = await _controller.PatchIdea(topicId, id, patch);

            // Assert
            Assert.IsType<ForbidResult>(result);
        }

        [Fact]
        public async Task PatchIdea_WhenConflict_ShouldReturn409WithMessage()
        {
            // Arrange
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();
            var patch = new PatchIdeaDto();
            var msg = "Invalid transition";

            _mockIdeaService.Setup(s => s.PatchIdea(topicId, id, patch, Guid.Parse(TEST_USER_ID)))
                .ThrowsAsync(new InvalidOperationException(msg));

            // Act
            var result = await _controller.PatchIdea(topicId, id, patch);

            // Assert
            var conflict = Assert.IsType<ConflictObjectResult>(result);
            conflict.Value.Should().BeEquivalentTo(new { message = msg });
        }

        [Fact]
        public async Task UpdateStatus_WhenSuccess_ShouldReturnOkWithUpdated()
        {
            // Arrange
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();
            var statusDto = new UpdateIdeaStatusDto { Status = IdeaStatus.Accepted };
            var updated = new IdeaDetailDto { Id = id, Status = IdeaStatus.Accepted };

            _mockIdeaService.Setup(s => s.UpdateStatus(topicId, id, statusDto, Guid.Parse(TEST_USER_ID)))
                .ReturnsAsync(updated);

            // Act
            var result = await _controller.UpdateStatus(topicId, id, statusDto);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            ok.Value.Should().BeEquivalentTo(updated);
        }

        [Fact]
        public async Task UpdateStatus_WhenNotFound_ShouldReturnNotFound()
        {
            // Arrange
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();
            var statusDto = new UpdateIdeaStatusDto { Status = IdeaStatus.Rejected };

            _mockIdeaService.Setup(s => s.UpdateStatus(topicId, id, statusDto, Guid.Parse(TEST_USER_ID)))
                .ReturnsAsync((IdeaDetailDto?)null);

            // Act
            var result = await _controller.UpdateStatus(topicId, id, statusDto);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateStatus_WhenUnauthorized_ShouldReturnForbid()
        {
            // Arrange
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();
            var statusDto = new UpdateIdeaStatusDto { Status = IdeaStatus.Active };

            _mockIdeaService.Setup(s => s.UpdateStatus(topicId, id, statusDto, Guid.Parse(TEST_USER_ID)))
                .ThrowsAsync(new UnauthorizedAccessException());

            // Act
            var result = await _controller.UpdateStatus(topicId, id, statusDto);

            // Assert
            Assert.IsType<ForbidResult>(result);
        }

        [Fact]
        public async Task DeleteIdea_WhenSuccess_ShouldReturnNoContent()
        {
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();

            _mockIdeaService.Setup(s => s.DeleteIdea(topicId, id, Guid.Parse(TEST_USER_ID)))
                .ReturnsAsync(true);

            var result = await _controller.DeleteIdea(topicId, id);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteIdea_WhenNotFound_ShouldReturnNotFound()
        {
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();

            _mockIdeaService.Setup(s => s.DeleteIdea(topicId, id, Guid.Parse(TEST_USER_ID)))
                .ReturnsAsync(false);

            var result = await _controller.DeleteIdea(topicId, id);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteIdea_WhenUnauthorized_ShouldReturnForbid()
        {
            SetupAuthenticatedUser();
            var topicId = Guid.NewGuid();
            var id = Guid.NewGuid();

            _mockIdeaService.Setup(s => s.DeleteIdea(topicId, id, Guid.Parse(TEST_USER_ID)))
                .ThrowsAsync(new UnauthorizedAccessException());

            var result = await _controller.DeleteIdea(topicId, id);

            Assert.IsType<ForbidResult>(result);
        }
    }
}
