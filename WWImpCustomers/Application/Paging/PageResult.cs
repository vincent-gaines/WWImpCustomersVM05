
using System.Collections.Generic;

namespace WWImpCustomers.Application.Paging
{
    public sealed class PageResult<T>
    {
        public IReadOnlyList<T> Items { get; }
        public int TotalCount { get; }
        public int PageNumber { get; }
        public int PageSize { get; }

        public PageResult(IReadOnlyList<T> items, int totalCount, int pageNumber, int pageSize)
        {
            Items = items;
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }

        public int TotalPages => (int)System.Math.Ceiling((double)TotalCount / PageSize);
    }
}
