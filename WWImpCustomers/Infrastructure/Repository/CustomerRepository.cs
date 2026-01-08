
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WWImpCustomers.Application.DTOs;
using WWImpCustomers.Application.Paging;
using WWImpCustomers.Application.Queries;
using WWImpCustomers.Infrastructure.Entities;
using WWImpCustomers.Application.DTOs;
using WWImpCustomers.Application.Paging;
using WWImpCustomers.Application.Queries;
using WWImpCustomers.Infrastructure;
using WWImpCustomers.Infrastructure.Entities;

namespace WWImpCustomers.Infrastructure
{
    public sealed class CustomerRepository : ICustomerRepository
    {
        private readonly WwiDbContext _db;

        public CustomerRepository(WwiDbContext db) => _db = db;

        public async Task<PageResult<CustomerDto>> SearchAsync(CustomerQuery query, CancellationToken ct = default)
        {
            var text = query.SearchText?.Trim();

            IQueryable<Customer> customers = _db.Customers.AsNoTracking();

            if (!string.IsNullOrEmpty(text))
            {
                // LIKE across common fields
                customers = customers.Where(c =>
                    EF.Functions.Like(c.CustomerName, $"%{text}%") ||
                    EF.Functions.Like(c.PhoneNumber ?? string.Empty, $"%{text}%") ||
                    EF.Functions.Like(c.WebsiteUrl ?? string.Empty, $"%{text}%"));
            }

            var total = await customers.CountAsync(ct);

            var page = query.Page;
            var items = await customers
                .OrderBy(c => c.CustomerName)
                .Skip(page.Skip)
                .Take(page.PageSize)
                .Select(c => new CustomerDto
                {
                    Id = c.CustomerId,
                    Name = c.CustomerName,
                    Phone = c.PhoneNumber,
                    Fax = c.FaxNumber,
                    Website = c.WebsiteUrl,
                    Address1 = c.DeliveryAddressLine1,
                    Address2 = c.DeliveryAddressLine2,
                    PostalCode = c.DeliveryPostalCode
                })
                .ToListAsync(ct);

            return new PageResult<CustomerDto>(items, total, page.PageNumber, page.PageSize);
        }
    }
}
