
namespace WWImpCustomers.Infrastructure.Entities
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? FaxNumber { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? DeliveryAddressLine1 { get; set; }
        public string? DeliveryAddressLine2 { get; set; }
        public string? DeliveryPostalCode { get; set; }
    }
}

