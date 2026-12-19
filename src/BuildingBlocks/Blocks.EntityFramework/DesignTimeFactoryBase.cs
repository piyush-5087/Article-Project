

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Blocks.EntityFrameworkCore;

public abstract class DesignTimeFactoryBase<TContext>
    : IDesignTimeDbContextFactory<TContext>
    where TContext : DbContext
{
    public TContext CreateDbContext(string[] args)
    {
        var config = Host.CreateApplicationBuilder(args).Configuration;
        var connectionString = config.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Missing 'ConnectionStrings:Database'.");
        
        var builder = new DbContextOptionsBuilder<TContext>();
        
        ConfigureProvider(builder, connectionString);
        //builder.UseSqlServer(cs);
        
        var ctx = Activator.CreateInstance(typeof(TContext), builder.Options) as TContext
            ?? throw new InvalidOperationException($"{typeof(TContext).Name} needs ctor(DbContextOptions<{typeof(TContext).Name}>).>");
        return ctx;
    }

    protected abstract void ConfigureProvider(DbContextOptionsBuilder<TContext> b, string cs);
}
