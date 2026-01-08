
using System.Threading;
using System.Threading.Tasks;
using WWImpCustomers.Application.DTOs;
using WWImpCustomers.Application.Paging;
using WWImpCustomers.Application.Queries;
using WWImpCustomers.Application.DTOs;
using WWImpCustomers.Application.Paging;
using WWImpCustomers.Application.Queries;

namespace WWImpCustomers.Infrastructure
{
    public interface ICustomerRepository
    {
        Task<PageResult<CustomerDto>> SearchAsync(CustomerQuery query, CancellationToken ct = default);
    }
}
