
using WWImpCustomers.Application.Paging;
using WWImpCustomers.Application.Paging;

namespace WWImpCustomers.Application.Queries
{
    public sealed class CustomerQuery
    {
        public string? SearchText { get; init; }   // matches name/phone/website (LIKE %text%)
        public PageRequest Page { get; init; } = new PageRequest(1, 25);
    }
}
