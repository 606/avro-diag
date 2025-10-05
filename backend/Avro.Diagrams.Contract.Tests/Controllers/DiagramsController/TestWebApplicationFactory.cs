using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace MermaidWhiteboardEditor.Contract.Tests.Controllers.DiagramsController;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration
            var dbContextDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(Microsoft.EntityFrameworkCore.DbContextOptions<Avro.Diagrams.Infrastructure.Data.ApplicationDbContext>));
            if (dbContextDescriptor != null)
            {
                services.Remove(dbContextDescriptor);
            }

            // Remove the existing DatabaseOptions registration
            var optionsDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(Microsoft.Extensions.Options.IOptions<Avro.Diagrams.Infrastructure.Options.DatabaseOptions>));
            if (optionsDescriptor != null)
            {
                services.Remove(optionsDescriptor);
            }

            // Add mock DatabaseOptions for testing
            services.AddSingleton<Microsoft.Extensions.Options.IOptions<Avro.Diagrams.Infrastructure.Options.DatabaseOptions>>(new TestDatabaseOptions());

            // Add in-memory database for testing
            services.AddDbContext<Avro.Diagrams.Infrastructure.Data.ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase("TestDatabase");
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            });
        });

        return base.CreateHost(builder);
    }

    private class TestDatabaseOptions : Microsoft.Extensions.Options.IOptions<Avro.Diagrams.Infrastructure.Options.DatabaseOptions>
    {
        public Avro.Diagrams.Infrastructure.Options.DatabaseOptions Value => new()
        {
            ConnectionString = "InMemoryDatabase",
            EnableSensitiveDataLogging = true,
            EnableDetailedErrors = true
        };
    }
}
