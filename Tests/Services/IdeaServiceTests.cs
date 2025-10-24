using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

using cis_csharp.Data;
using cis_csharp.Dtos;
using cis_csharp.Models;
using cis_csharp.Services;

namespace cis_csharp.Tests.Services
{
    public class IdeaServiceTests
    {
        private static MySqlDbContext BuildContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<MySqlDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .EnableSensitiveDataLogging()
                .Options;

            return new MySqlDbContext(options);
        }

        private static (Guid topicOwner, Guid otherUser) SeedBasic(MySqlDbContext ctx, Guid topicId)
        {
            var owner = Guid.NewGuid();
            var other = Guid.NewGuid();

            ctx.Topics.Add(new Topic
            {
                Id = topicId,
                OwnerId = owner,
                Title = "T",
                Description = "D",
                CreatedAt = DateTimeOffset.UtcNow
            });

            ctx.SaveChanges();
            return (owner, other);
        }

        

        private static Idea AddIdea(MySqlDbContext ctx, Guid topicId, Guid ownerId, string title = "Idea", IdeaStatus status = IdeaStatus.Active, DateTimeOffset? created = null)
        {
            // var topic = new Topic
            // {
            //     Id = topicId,
            //     OwnerId = ownerId,
            //     Title = "Topic Test",
            //     Description = "Desc",
            //     CreatedAt = DateTimeOffset.UtcNow
            // };

            var idea = new Idea
            {
                Id = Guid.NewGuid(),
                TopicId = topicId,
                OwnerId = ownerId,
                Title = title,
                Description = "Desc",
                CreatedAt = created ?? DateTimeOffset.UtcNow,
                Status = status,
                Topic = null!
            };

            ctx.Ideas.Add(idea);
            ctx.SaveChanges();
            return idea;
        }

        private static void AddVotes(MySqlDbContext ctx, Guid ideaId, int n)
        {
            
            for (int i = 0; i < n; i++)
            {
                var idea = ctx.Ideas.First(i => i.Id == ideaId);
                ctx.Votes.Add(new Vote
                {
                    Id = Guid.NewGuid(),
                    IdeaId = ideaId,
                    UserId = Guid.NewGuid(),
                    CreatedAt = DateTimeOffset.UtcNow,
                    Idea = null!
                });
            }
            ctx.SaveChanges();
        }

        [Fact]
        public async Task GetAllPaged_ShouldReturnPagedAndOrderedByCreatedDesc()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(GetAllPaged_ShouldReturnPagedAndOrderedByCreatedDesc));
            var (owner, _) = SeedBasic(ctx, topicId);

            AddIdea(ctx, topicId, owner, "A", IdeaStatus.Active, DateTimeOffset.UtcNow.AddMinutes(-30));
            AddIdea(ctx, topicId, owner, "B", IdeaStatus.Active, DateTimeOffset.UtcNow.AddMinutes(-10));
            AddIdea(ctx, topicId, owner, "C", IdeaStatus.Active, DateTimeOffset.UtcNow.AddMinutes(-20));

            var service = new IdeaService(ctx);

            var (ideas, total) = await service.GetAllPaged(topicId, status: null, page: 1, pageSize: 2);

            total.Should().Be(3);
            ideas.Should().HaveCount(2);
            ideas.Select(i => i.Title).Should().ContainInOrder("B", "C");
        }

        [Fact]
        public async Task GetAllPaged_ShouldFilterByStatus_StringParsingIsCaseInsensitive()
        {
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(GetAllPaged_ShouldFilterByStatus_StringParsingIsCaseInsensitive));
            var (owner, _) = SeedBasic(ctx, topicId);

            AddIdea(ctx, topicId, owner, "Active1", IdeaStatus.Active);
            AddIdea(ctx, topicId, owner, "Accepted1", IdeaStatus.Accepted);
            AddIdea(ctx, topicId, owner, "Accepted2", IdeaStatus.Accepted);

            var service = new IdeaService(ctx);

            var (ideas, total) = await service.GetAllPaged(topicId, status: "accepted", page: 1, pageSize: 10);

            total.Should().Be(2);
            ideas.Should().OnlyContain(i => i.Status == IdeaStatus.Accepted);
        }

        [Fact]
        public async Task GetAllPaged_ShouldCoerceInvalidPageAndPageSizeToDefaults()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(GetAllPaged_ShouldCoerceInvalidPageAndPageSizeToDefaults));
            var (owner, _) = SeedBasic(ctx, topicId);

            for (int i = 0; i < 12; i++)
                AddIdea(ctx, topicId, owner, $"I{i}");

            var service = new IdeaService(ctx);

            var (ideas, total) = await service.GetAllPaged(topicId, status: null, page: 0, pageSize: 0);

            // Assert
            total.Should().Be(12);
            ideas.Should().HaveCount(10);
        }

        [Fact]
        public async Task GetIdeaById_ShouldReturnIdeaWithVoteCount()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(GetIdeaById_ShouldReturnIdeaWithVoteCount));
            var (owner, _) = SeedBasic(ctx, topicId);

            var idea = AddIdea(ctx, topicId, owner);
            AddVotes(ctx, idea.Id, 3);

            var service = new IdeaService(ctx);

            // Act
            var detail = await service.GetIdeaById(topicId, idea.Id);

            // Assert
            detail.Should().NotBeNull();
            detail!.Id.Should().Be(idea.Id);
            detail.VoteCount.Should().Be(3);
        }

        [Fact]
        public async Task GetIdeaById_WhenNotFound_ShouldReturnNull()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(GetIdeaById_WhenNotFound_ShouldReturnNull));
            SeedBasic(ctx, topicId);
            var service = new IdeaService(ctx);

            // Act
            var detail = await service.GetIdeaById(topicId, Guid.NewGuid());

            // Assert
            detail.Should().BeNull();
        }

        [Fact]
        public async Task CreateIdea_ShouldCreateActiveIdeaAndReturnDetailWithZeroVotes()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(CreateIdea_ShouldCreateActiveIdeaAndReturnDetailWithZeroVotes));
            var (owner, _) = SeedBasic(ctx, topicId);
            var service = new IdeaService(ctx);

            var dto = new CreateIdeaDto { Title = "New", Description = "Desc" };

            // Act
            var result = await service.CreateIdea(topicId, dto, owner);

            // Assert
            result.Status.Should().Be(IdeaStatus.Active);
            result.VoteCount.Should().Be(0);
            var exists = await ctx.Ideas.AnyAsync(i => i.Id == result.Id && i.TopicId == topicId);
            exists.Should().BeTrue();
        }

        [Fact]
        public async Task CreateIdea_WhenTopicDoesNotExist_ShouldThrowInvalidOperation()
        {
            // Arrange
            await using var ctx = BuildContext(nameof(CreateIdea_WhenTopicDoesNotExist_ShouldThrowInvalidOperation));
            var service = new IdeaService(ctx);
            var dto = new CreateIdeaDto { Title = "X", Description = "Y" };

            // Act
            var act = async () => await service.CreateIdea(Guid.NewGuid(), dto, Guid.NewGuid());

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Topic not found*");
        }

        [Fact]
        public async Task PatchIdea_WhenOwnerAndNoVotes_ShouldUpdateFields()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(PatchIdea_WhenOwnerAndNoVotes_ShouldUpdateFields));
            var (owner, other) = SeedBasic(ctx, topicId);
            var idea = AddIdea(ctx, topicId, owner, "OldTitle");
            var service = new IdeaService(ctx);

            var patch = new PatchIdeaDto { Title = "NewTitle", Description = "NewDesc" };

            // Act
            var updated = await service.PatchIdea(topicId, idea.Id, patch, owner);

            // Assert
            updated.Should().NotBeNull();
            updated!.Title.Should().Be("NewTitle");
            updated.Description.Should().Be("NewDesc");
        }

        [Fact]
        public async Task PatchIdea_WhenNotOwner_ShouldThrowUnauthorized()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(PatchIdea_WhenNotOwner_ShouldThrowUnauthorized));
            var (owner, other) = SeedBasic(ctx, topicId);
            var idea = AddIdea(ctx, topicId, owner);
            var service = new IdeaService(ctx);

            // Act
            var act = async () => await service.PatchIdea(topicId, idea.Id, new PatchIdeaDto { Title = "X" }, other);

            // Assert
            await act.Should().ThrowAsync<UnauthorizedAccessException>();
        }

        [Fact]
        public async Task PatchIdea_WhenHasVotes_ShouldThrowInvalidOperation()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(PatchIdea_WhenHasVotes_ShouldThrowInvalidOperation));
            var (owner, _) = SeedBasic(ctx, topicId);
            var idea = AddIdea(ctx, topicId, owner);
            AddVotes(ctx, idea.Id, 2);
            var service = new IdeaService(ctx);

            // Act
            var act = async () => await service.PatchIdea(topicId, idea.Id, new PatchIdeaDto { Title = "X" }, owner);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*cannot be edited after receiving votes*");
        }

        [Fact]
        public async Task PatchIdea_WhenIdeaNotFound_ShouldReturnNull()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(PatchIdea_WhenIdeaNotFound_ShouldReturnNull));
            var (owner, _) = SeedBasic(ctx, topicId);
            var service = new IdeaService(ctx);

            // Act
            var result = await service.PatchIdea(topicId, Guid.NewGuid(), new PatchIdeaDto { Title = "X" }, owner);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdateStatus_WhenTopicOwner_ShouldUpdateEnumAndReturnDetailWithVotes()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(UpdateStatus_WhenTopicOwner_ShouldUpdateEnumAndReturnDetailWithVotes));
            var (owner, _) = SeedBasic(ctx, topicId);
            var idea = AddIdea(ctx, topicId, owner, status: IdeaStatus.Active);
            AddVotes(ctx, idea.Id, 5);

            var service = new IdeaService(ctx);

            // Act
            var updated = await service.UpdateStatus(topicId, idea.Id, new UpdateIdeaStatusDto { Status = IdeaStatus.Accepted }, owner);

            // Assert
            updated.Should().NotBeNull();
            updated!.Status.Should().Be(IdeaStatus.Accepted);
            updated.VoteCount.Should().Be(5);
        }

        [Fact]
        public async Task UpdateStatus_WhenNotTopicOwner_ShouldThrowUnauthorized()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(UpdateStatus_WhenNotTopicOwner_ShouldThrowUnauthorized));
            var (owner, other) = SeedBasic(ctx, topicId);
            var idea = AddIdea(ctx, topicId, owner);

            var service = new IdeaService(ctx);

            // Act
            var act = async () => await service.UpdateStatus(topicId, idea.Id, new UpdateIdeaStatusDto { Status = IdeaStatus.Rejected }, other);

            // Assert
            await act.Should().ThrowAsync<UnauthorizedAccessException>();
        }

        [Fact]
        public async Task UpdateStatus_WhenTopicNotFound_ShouldReturnNull()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(UpdateStatus_WhenTopicNotFound_ShouldReturnNull));
            var service = new IdeaService(ctx);

            // Act
            var result = await service.UpdateStatus(topicId, Guid.NewGuid(), new UpdateIdeaStatusDto { Status = IdeaStatus.Accepted }, Guid.NewGuid());

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdateStatus_WhenIdeaNotFound_ShouldReturnNull()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(UpdateStatus_WhenIdeaNotFound_ShouldReturnNull));
            var (owner, _) = SeedBasic(ctx, topicId);
            var service = new IdeaService(ctx);

            // Act
            var result = await service.UpdateStatus(topicId, Guid.NewGuid(), new UpdateIdeaStatusDto { Status = IdeaStatus.Accepted }, owner);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeleteIdea_WhenTopicOwnerAndIdeaExists_ShouldReturnTrueAndRemove()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(DeleteIdea_WhenTopicOwnerAndIdeaExists_ShouldReturnTrueAndRemove));
            var (owner, _) = SeedBasic(ctx, topicId);
            var idea = AddIdea(ctx, topicId, owner);

            var service = new IdeaService(ctx);

            // Act
            var ok = await service.DeleteIdea(topicId, idea.Id, owner);

            // Assert
            ok.Should().BeTrue();
            (await ctx.Ideas.FindAsync(idea.Id)).Should().BeNull();
        }

        [Fact]
        public async Task DeleteIdea_WhenNotTopicOwner_ShouldThrowUnauthorized()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(DeleteIdea_WhenNotTopicOwner_ShouldThrowUnauthorized));
            var (owner, other) = SeedBasic(ctx, topicId);
            var idea = AddIdea(ctx, topicId, owner);
            var service = new IdeaService(ctx);

            // Act
            var act = async () => await service.DeleteIdea(topicId, idea.Id, other);

            // Assert
            await act.Should().ThrowAsync<UnauthorizedAccessException>();
        }

        [Fact]
        public async Task DeleteIdea_WhenTopicNotFound_ShouldReturnFalse()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(DeleteIdea_WhenTopicNotFound_ShouldReturnFalse));
            var service = new IdeaService(ctx);

            // Act
            var ok = await service.DeleteIdea(topicId, Guid.NewGuid(), Guid.NewGuid());

            // Assert
            ok.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteIdea_WhenIdeaNotFound_ShouldReturnFalse()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            await using var ctx = BuildContext(nameof(DeleteIdea_WhenIdeaNotFound_ShouldReturnFalse));
            var (owner, _) = SeedBasic(ctx, topicId);
            var service = new IdeaService(ctx);

            // Act
            var ok = await service.DeleteIdea(topicId, Guid.NewGuid(), owner);

            // Assert
            ok.Should().BeFalse();
        }
    }
}
