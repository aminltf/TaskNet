using MediatR;
using TaskNet.Application.Abstractions.Repositories;
using TaskNet.Domain.Entities;
using TaskNet.Domain.IDs;
using TaskNet.Shared.Kernel.Time;

namespace TaskNet.Application.Projects.Commands.RenameProject;

public sealed class RenameProjectCommandHandler : IRequestHandler<RenameProjectCommand, bool>
{
    private readonly IRepository<Project, ProjectId> _repo;
    private readonly IClock _clock;

    public RenameProjectCommandHandler(IRepository<Project, ProjectId> repo, IClock clock)
    { _repo = repo; _clock = clock; }

    public async Task<bool> Handle(RenameProjectCommand cmd, CancellationToken ct)
    {
        var id = new ProjectId(Guid.Parse(cmd.ProjectId));
        var project = await _repo.GetByIdAsync(id, ct);
        if (project is null || project.UserId != cmd.UserId) return false;

        project.Rename(cmd.NewName, _clock);
        _repo.Update(project); // Commit in Pipeline
        return true;
    }
}
