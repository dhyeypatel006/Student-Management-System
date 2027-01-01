namespace Student_Management_System.ViewModels
{
    public class PaginatedList<T>
    {
        public IReadOnlyList<T> Items { get; }
        public int PageIndex { get; }
        public int PageSize { get; }
        public int TotalCount { get; }
        public int TotalPages { get; }

        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;
        public int FirstItemIndex => TotalCount == 0 ? 0 : ((PageIndex - 1) * PageSize) + 1;
        public int LastItemIndex => Math.Min(PageIndex * PageSize, TotalCount);

        public PaginatedList(IReadOnlyList<T> items, int count, int pageIndex, int pageSize)
        {
            PageSize = pageSize < 1 ? 10 : pageSize;
            TotalCount = count;
            TotalPages = Math.Max(1, (int)Math.Ceiling(count / (double)PageSize));
            PageIndex = Math.Clamp(pageIndex, 1, TotalPages);
            Items = items;
        }
    }
}
