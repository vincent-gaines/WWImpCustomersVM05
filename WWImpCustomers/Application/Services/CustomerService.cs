
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WWImpCustomers.Application.DTOs;
using WWImpCustomers.Application.Paging;
using WWImpCustomers.Application.Queries;
using WWImpCustomers.Infrastructure;
using WWImpCustomers.Application.DTOs;
using WWImpCustomers.Application.Paging;
using WWImpCustomers.Application.Queries;
using WWImpCustomers.Application.Services;


namespace WWImpCustomers.Application.Services
{
    public sealed class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;

        public CustomerService(ICustomerRepository repo) => _repo = repo;

        public async Task<PageResult<CustomerDto>> SearchAsync(CustomerQuery query, CancellationToken ct = default)
        {
            return await _repo.SearchAsync(query, ct);
        }
    }
}

