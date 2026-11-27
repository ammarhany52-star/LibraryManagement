namespace Library.BLL.Models
{
    public interface IPaginated
    {
        int PageIndex { get; }
        int TotalPages { get; }
        int TotalCount { get; }
        bool HasPreviousPage { get; }
        bool HasNextPage { get; }
    }
}
