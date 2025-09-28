namespace TaskNet.Shared.Kernel.Paging;

public enum SortDirection { Asc, Desc }

public readonly record struct PageRequest(int Page, int Size)
{
    public int Offset => Math.Max(0, (Page <= 0 ? 0 : Page - 1) * Math.Clamp(Size, 1, 500));
    public int Limit => Math.Clamp(Size, 1, 500);
    public static PageRequest Of(int page = 1, int size = 20) => new(page, size);
}
