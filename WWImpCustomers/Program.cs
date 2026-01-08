using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WWImpCustomers.Application.Paging;
using WWImpCustomers.Application.Services;
using WWImpCustomers.Infrastructure;
using WWImpCustomers.Presentation;
using WWImpCustomers;
using WWImpCustomers.Application.Services;
using WWImpCustomers.Infrastructure;
using WWImpCustomers.Presentation;
using System.Windows.Forms; 

namespace WWImpCustomers
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var host = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((ctx, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((ctx, services) =>
                {
                    var cs = ctx.Configuration.GetConnectionString("Wwi")
                             ?? throw new InvalidOperationException("Missing connection string 'Wwi'.");

                    services.AddDbContext<WwiDbContext>(opt =>
                        opt.UseSqlServer(cs));

                    services.AddScoped<ICustomerRepository, CustomerRepository>();
                    services.AddScoped<ICustomerService, CustomerService>();

                    // WinForms DI
                    services.AddScoped<MainForm>();
                })
                .Build();

            using var scope = host.Services.CreateScope();
            var mainForm = scope.ServiceProvider.GetRequiredService<MainForm>();
            System.Windows.Forms.Application.Run(mainForm); 
        }
    }
}
