using TaskNet.Application.Abstractions.Commands;

namespace TaskNet.Application.Projects.Commands.RenameProject;

public sealed record RenameProjectCommand(string UserId, string ProjectId, string NewName) : ICommand<bool>;
