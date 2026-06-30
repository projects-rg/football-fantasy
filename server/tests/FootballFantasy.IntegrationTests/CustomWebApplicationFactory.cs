using FootballFantasy.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FootballFantasy.IntegrationTests;

/// <summary>
/// Boots the real application for integration tests, replacing SQL Server with
/// an in-memory database so no external infrastructure is needed.
///
/// WHY THIS IS TRICKY:
/// AddDbContext registers several internal EF Core descriptors, not just DbContextOptions.
/// The key internal one is IDbContextOptionsFactory<AppDbContext> — a factory that creates
/// the options object. If it still targets SqlServer after we swap to InMemory, EF Core
/// sees both providers registered and throws.
///
/// The safest removal strategy is to find ALL service descriptors whose ServiceType is
/// generic and contains AppDbContext as a type argument — this catches the factory and
/// any other generic EF Core service tied to our specific context type.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // ── Remove all DbContext descriptors for AppDbContext ───────────────────
            //
            // We need to remove four categories of service registration:
            //
            // 1. The DbContext itself (AppDbContext, registered as Scoped)
            // 2. DbContextOptions<AppDbContext> (the options object)
            // 3. DbContextOptions (the non-generic base — points to same options)
            // 4. Any generic EF Core service that has AppDbContext as a type parameter.
            //    This catches IDbContextOptionsFactory<AppDbContext> and any other
            //    internal EF Core types without coupling to their full type names,
            //    which change between EF Core versions.
            //
            // RemoveAll(Type) removes ALL descriptors with that ServiceType.

            // Non-generic removals
            services.RemoveAll(typeof(AppDbContext));
            services.RemoveAll(typeof(DbContextOptions<AppDbContext>));
            services.RemoveAll(typeof(DbContextOptions));

            // Generic removals: find every descriptor whose ServiceType is generic
            // and has AppDbContext as one of its type arguments. This catches
            // IDbContextOptionsFactory<AppDbContext> and similar internal types.
            var genericDescriptorsToRemove = services
                .Where(d =>
                    d.ServiceType.IsGenericType &&
                    d.ServiceType.GenericTypeArguments.Contains(typeof(AppDbContext)))
                .ToList();

            foreach (var descriptor in genericDescriptorsToRemove)
                services.Remove(descriptor);

            // ── Register a fresh InMemory DbContext ──────────────────────────────────
            // After the removals above, there are zero EF Core services for AppDbContext.
            // This AddDbContext call registers them all fresh, pointing only to InMemory.
            //
            // WHY A FIXED NAME (not Guid.NewGuid()):
            // The lambda passed to AddDbContext is evaluated lazily by the options factory,
            // which may be Scoped. If the Guid moved each time, every HTTP request in the
            // test would get a brand-new empty database — so a player created in POST
            // would be invisible to the subsequent GET. A fixed name means all requests
            // within the same test run share one in-memory store.
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("IntegrationTestDb"));
        });
    }
}
