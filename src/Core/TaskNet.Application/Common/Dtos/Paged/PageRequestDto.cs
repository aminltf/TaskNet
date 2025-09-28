namespace TaskNet.Application.Common.Dtos.Paged;

public sealed record PageRequestDto(int Page = 1, int Size = 20, string? Sort = null, string? Dir = "asc");
