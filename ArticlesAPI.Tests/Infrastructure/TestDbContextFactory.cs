using ArticlesAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ArticlesAPI.Tests.Infrastructure;

public class TestDbContextFactory
{
    public static ArticlesDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ArticlesDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => 
            {
                warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning);
                warnings.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning);
            })
            .EnableSensitiveDataLogging()
            .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Warning)))
            .Options;

        var context = new ArticlesDbContext(options);
        return context;
    }
}
