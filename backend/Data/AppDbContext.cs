using System.Text.RegularExpressions;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<BillingPayment> BillingPayments => Set<BillingPayment>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Interaction> Interactions => Set<Interaction>();
    public DbSet<SiteVisit> SiteVisits => Set<SiteVisit>();
    public DbSet<Deal> Deals => Set<Deal>();
    public DbSet<DealPayment> DealPayments => Set<DealPayment>();

    protected override void ConfigureConventions(ModelConfigurationBuilder c) =>
        c.Properties<DateTimeOffset>().HaveConversion<UtcConverter>();

    private sealed class UtcConverter() : ValueConverter<DateTimeOffset, DateTimeOffset>(
        v => v.ToUniversalTime(), v => v);

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasDefaultSchema("public");
        b.Ignore<OrgEntity>();
        b.Entity<Plan>().HasKey(x => x.Code);
        b.Entity<BillingPayment>().HasKey(x => x.RazorpayPaymentId);

        foreach (var entity in b.Model.GetEntityTypes())
        {
            var builder = b.Entity(entity.ClrType);
            builder.ToTable(Snake(entity.GetTableName()!));

            foreach (var p in entity.GetProperties())
            {
                var column = builder.Property(p.Name);
                column.HasColumnName(Snake(p.Name));

                if (p.Name == "Id" && entity.ClrType != typeof(Profile))
                    column.HasDefaultValueSql("gen_random_uuid()");
                if (p.Name is "CreatedAt" or "UpdatedAt" or "PaidAt")
                    column.HasDefaultValueSql("now()");
                if (p.Name == "TrialEndsAt")
                    column.HasDefaultValueSql("now() + interval '14 days'");
            }
        }
    }

    private static string Snake(string name) =>
        Regex.Replace(name, "(?<=[a-z0-9])[A-Z]", "_$0").ToLowerInvariant();
}
