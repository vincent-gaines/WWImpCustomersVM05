
namespace WWImpCustomers.Application.Paging
{
    public sealed class PageRequest
    {
        public int PageNumber { get; }
        public int PageSize { get; }

        public PageRequest(int pageNumber, int pageSize)
        {
            PageNumber = pageNumber < 1 ? 1 : pageNumber;
            PageSize = pageSize is < 1 or > 500 ? 25 : pageSize;
        }

        public int Skip => (PageNumber - 1) * PageSize;
        public override string ToString() => $"Page {PageNumber}, Size {PageSize}";
    }
}

