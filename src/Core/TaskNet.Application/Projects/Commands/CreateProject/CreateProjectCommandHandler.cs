using AutoMapper;
using MediatR;
using TaskNet.Application.Abstractions.Repositories;
using TaskNet.Application.Common.Dtos.Projects;
using TaskNet.Domain.Entities;
using TaskNet.Domain.IDs;
using TaskNet.Shared.Kernel.Time;

namespace TaskNet.Application.Projects.Commands.CreateProject;

public sealed class CreateProjectCommandHandler
    : IRequestHandler<CreateProjectCommand, CreateProjectResult>
{
    private readonly IRepository<Project, ProjectId> _repo;
    private readonly IMapper _mapper;
    private readonly IClock _clock;

    public CreateProjectCommandHandler(IRepository<Project, ProjectId> repo, IMapper mapper, IClock clock)
    { _repo = repo; _mapper = mapper; _clock = clock; }

    public async Task<CreateProjectResult> Handle(CreateProjectCommand cmd, CancellationToken ct)
    {
        var project = Project.Create(cmd.UserId, cmd.Name, _clock, cmd.Color);
        await _repo.AddAsync(project, ct);              // Commit in UnitOfWorkBehavior
        var dto = _mapper.Map<ProjectDto>(project);
        return new CreateProjectResult(dto);
    }
}
