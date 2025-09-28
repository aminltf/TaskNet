namespace TaskNet.Shared.Kernel.Paging;

public sealed class PageResult<T>
{
    public IReadOnlyList<T> Items { get; }
    public int Total { get; }
    public int Page { get; }
    public int Size { get; }

    public PageResult(IEnumerable<T> items, int total, int page, int size)
    {
        Items = items.ToList().AsReadOnly();
        Total = total;
        Page = page;
        Size = size;
    }
}
