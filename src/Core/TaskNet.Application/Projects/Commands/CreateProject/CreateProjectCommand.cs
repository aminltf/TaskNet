using TaskNet.Application.Abstractions.Commands;
using TaskNet.Application.Common.Dtos.Projects;

namespace TaskNet.Application.Projects.Commands.CreateProject;

public sealed record CreateProjectCommand(string UserId, string Name, string? Color)
    : ICommand<CreateProjectResult>;

public sealed record CreateProjectResult(ProjectDto Project);
