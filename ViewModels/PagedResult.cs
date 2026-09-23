namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// A single page of results plus pagination metadata.
/// </summary>
/// <typeparam name="T">Type of the paged item.</typeparam>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = new List<T>();

    public int TotalCount { get; init; }

    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;

    public int TotalPages => PageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    public bool HasPrevious => PageNumber > 1;

    public bool HasNext => PageNumber < TotalPages;

    public int FirstItemIndex => TotalCount == 0 ? 0 : (PageNumber - 1) * PageSize + 1;

    public int LastItemIndex => Math.Min(PageNumber * PageSize, TotalCount);
}
