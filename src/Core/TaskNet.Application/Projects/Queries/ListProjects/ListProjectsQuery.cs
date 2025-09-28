using TaskNet.Application.Abstractions.Queries;
using TaskNet.Application.Common.Dtos.Paged;
using TaskNet.Application.Common.Dtos.Projects;

namespace TaskNet.Application.Projects.Queries.ListProjects;

public sealed record ListProjectsQuery(
    string UserId,
    string? Search,
    string? Status,      // "Active" | "Archived"
    PageRequestDto Page) : IQuery<ListProjectsResult>;

public sealed record ListProjectsResult(
    PageResultDto<ProjectDto> Projects);
