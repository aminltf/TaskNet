namespace TaskNet.Application.Common.Dtos.Paged;

public sealed class PageResultDto<T>
{
    public IReadOnlyList<T> Items { get; }
    public int Total { get; }
    public int Page { get; }
    public int Size { get; }
    public PageResultDto(IEnumerable<T> items, int total, int page, int size)
    {
        Items = items.ToList().AsReadOnly();
        Total = total; Page = page; Size = size;
    }
}
