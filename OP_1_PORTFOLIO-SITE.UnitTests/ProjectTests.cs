using CoreApi.Domain;
using CoreApi.Features.Projects.CreateProject;
using CoreApi.Features.Projects.GetProject;
using CoreApi.Features.Projects.GetProjects;
using CoreApi.Features.Projects.UpdateProject;
using CoreApi.Features.Projects.DeleteProject;
using Microsoft.AspNetCore.Http.HttpResults;
using OP_1_PORTFOLIO_SITE.UnitTests.Fakes;

namespace OP_1_PORTFOLIO_SITE.UnitTests;

public class ProjectTests
{
    [Fact]
    public async Task Create_ValidRequest_AddsEntityAndReturnsDto()
    {
        // Arrange
        var repository = new FakeProjectRepository();
        var request = new CreateProjectRequest
        {
            Name = "Portfolio",
            Description = "Mijn website",
            Category = "school",
            GitHubUrl = "https://github.com/example/portfolio",
            Image = "portfolio.png",
            AltText = "De homepage"
        };
        var before = DateTime.UtcNow;

        // Act
        var result = await CreateProjectHandler.CreateProjectHandle(request, repository);

        // Assert
        var created = Assert.IsType<CreatedAtRoute<CreateProjectResponse>>(result);
        var saved = Assert.Single(repository.Items);
        Assert.Equal(1, repository.AddCount);
        Assert.Equal(request.Name, saved.ProjectName);
        Assert.Equal(request.Description, saved.ProjectText);
        Assert.InRange(saved.Date, before, DateTime.UtcNow);
        Assert.NotNull(created.Value);
        Assert.Equal(saved.Id, created.Value.Id);
        Assert.Equal(saved.ProjectName, created.Value.Name);
        Assert.Equal(saved.ProjectText, created.Value.Description);
        Assert.Equal(saved.Date, created.Value.Date);
        Assert.Equal("GetProject", created.RouteName);
        Assert.Equal(saved.Id, created.RouteValues!["id"]);
        Assert.Equal(request.Category, saved.ProjectCategory);
        Assert.Equal(request.GitHubUrl, saved.GitHubUrl);
        Assert.Equal(request.Image, saved.ProjectImage);
        Assert.Equal(request.AltText, saved.ProjectAltText);
        Assert.Equal(saved.ProjectCategory, created.Value.Category);
        Assert.Equal(saved.GitHubUrl, created.Value.GitHubUrl);
        Assert.Equal(saved.ProjectImage, created.Value.Image);
        Assert.Equal(saved.ProjectAltText, created.Value.AltText);
    }

    [Fact]
    public async Task Get_ExistingId_ReturnsDto()
    {
        // Arrange
        var repository = new FakeProjectRepository();
        var item = new Project
        {
            Id = 7,
            ProjectName = "Bestaand",
            ProjectText = "Beschrijving",
            ProjectCategory = "school",
            GitHubUrl = "https://github.com/example/test",
            ProjectImage = "test.png",
            ProjectAltText = "Testafbeelding",
            Date = new DateTime(2026, 1, 1)
        };
        repository.Items.Add(item);

        // Act
        var result = await GetProjectHandler.GetProjectHandle(7, repository, CancellationToken.None);

        // Assert
        var response = Assert.IsType<Ok<GetProjectResponse>>(result);
        Assert.NotNull(response.Value);
        Assert.Equal(7, response.Value.Id);
        Assert.Equal(item.ProjectName, response.Value.Name);
        Assert.Equal(item.ProjectText, response.Value.Description);
        Assert.Equal(item.Date, response.Value.Date);
        Assert.Equal(item.ProjectCategory, response.Value.Category);
        Assert.Equal(item.GitHubUrl, response.Value.GitHubUrl);
        Assert.Equal(item.ProjectImage, response.Value.Image);
        Assert.Equal(item.ProjectAltText, response.Value.AltText);
    }


    [Fact]
    public async Task GetAll_EmptyList_ReturnsEmptyDtoList()
    {
        // Arrange
        var repository = new FakeProjectRepository();

        // Act
        var result = await GetProjectsHandler.GetProjectsHandle(repository, CancellationToken.None);

        // Assert
        var response = Assert.IsType<Ok<List<GetProjectsResponse>>>(result);
        Assert.NotNull(response.Value);
        Assert.Empty(response.Value);
    }


    [Fact]
    public async Task Update_ExistingId_ChangesFieldsButKeepsIdAndDate()
    {
        // Arrange
        var repository = new FakeProjectRepository();
        var originalDate = new DateTime(2026, 1, 1);
        var item = new Project { Id = 7, ProjectName = "Oud", Date = originalDate };
        repository.Items.Add(item);
        var request = new UpdateProjectRequest
        {
            Name = "Gewijzigd",
            Description = "Nieuwe tekst",
            Category = "personal",
            GitHubUrl = "https://github.com/example/new",
            Image = "nieuw.png",
            AltText = "Nieuwe afbeelding"
        };

        // Act
        var result = await UpdateProjectHandler.UpdateProjectHandle(7, request, repository, CancellationToken.None);

        // Assert
        Assert.IsType<NoContent>(result);
        Assert.Equal(1, repository.UpdateCount);
        Assert.Equal(7, item.Id);
        Assert.Equal(originalDate, item.Date);
        Assert.Equal(request.Name, item.ProjectName);
        Assert.Equal(request.Description, item.ProjectText);
        Assert.Equal(request.Category, item.ProjectCategory);
        Assert.Equal(request.GitHubUrl, item.GitHubUrl);
        Assert.Equal(request.Image, item.ProjectImage);
        Assert.Equal(request.AltText, item.ProjectAltText);
    }


    [Fact]
    public async Task Delete_ExistingId_RemovesOnlyRequestedItem()
    {
        // Arrange
        var repository = new FakeProjectRepository();
        repository.Items.Add(new Project { Id = 7 });
        repository.Items.Add(new Project { Id = 8 });

        // Act
        var result = await DeleteProjectHandler.DeleteProjectHandle(7, repository, CancellationToken.None);

        // Assert
        Assert.IsType<NoContent>(result);
        Assert.Equal(1, repository.DeleteCount);
        Assert.Equal(8, Assert.Single(repository.Items).Id);
    }

}
