using AutoMapper;
using MediatR;
using TaskNet.Application.Abstractions.Repositories;
using TaskNet.Application.Common.Dtos.Projects;
using TaskNet.Application.Common.Extensions;
using TaskNet.Domain.Entities;

namespace TaskNet.Application.Projects.Queries.ListProjects;

public sealed class ListProjectsQueryHandler
    : IRequestHandler<ListProjectsQuery, ListProjectsResult>
{
    private readonly IReadRepository<Project, TaskNet.Domain.IDs.ProjectId> _repo;
    private readonly IMapper _mapper;

    public ListProjectsQueryHandler(IReadRepository<Project, TaskNet.Domain.IDs.ProjectId> repo, IMapper mapper)
    { _repo = repo; _mapper = mapper; }

    public Task<ListProjectsResult> Handle(ListProjectsQuery q, CancellationToken ct)
    {
        var baseQ = _repo.Query().Where(p => p.UserId == q.UserId)
            .WhereIf(!string.IsNullOrWhiteSpace(q.Search),
                p => p.Name.Value.ToLower().Contains(q.Search!.ToLower()))
            .WhereIf(!string.IsNullOrWhiteSpace(q.Status),
                p => p.Status.Name == q.Status);

        var sortMap = new Dictionary<string, System.Linq.Expressions.Expression<Func<Project, object>>>
        {
            ["name"] = p => p.Name.Value,
            ["createdAt"] = p => p.CreatedAt,
            ["order"] = p => p.OrderIndex ?? int.MaxValue
        };

        var sorted = baseQ.ApplySorting(q.Page.Sort, q.Page.Dir, sortMap);
        var page = sorted.ToPageResult<Project, ProjectDto>(
            q.Page,
            projQ => projQ.Select(p => _mapper.Map<ProjectDto>(p)));

        return System.Threading.Tasks.Task.FromResult(new ListProjectsResult(page));
    }
}
