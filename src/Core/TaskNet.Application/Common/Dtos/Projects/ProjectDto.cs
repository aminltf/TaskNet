namespace TaskNet.Application.Common.Dtos.Projects;

public sealed record ProjectDto(string Id, string Name, string? Color, string Status, int? OrderIndex);
