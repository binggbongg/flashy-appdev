namespace FlashyWorkbench.Core.DTOs.Common;

public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; }
        = Array.Empty<T>();

    public int TotalCount { get; init; }

    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 25;

    public int TotalPages =>
        PageSize <= 0
            ? 1
            : Math.Max(
                1,
                (int)Math.Ceiling(
                    (double)TotalCount / PageSize));

    public bool HasPreviousPage =>
        PageNumber > 1;

    public bool HasNextPage =>
        PageNumber < TotalPages;

    public int FirstItemNumber =>
        Items.Count == 0
            ? 0
            : (PageNumber - 1) * PageSize + 1;

    public int LastItemNumber =>
        Items.Count == 0
            ? 0
            : (PageNumber - 1) * PageSize
                + Items.Count;
}