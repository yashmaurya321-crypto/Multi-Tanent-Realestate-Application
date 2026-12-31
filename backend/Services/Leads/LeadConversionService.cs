using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace backend.Services;

public interface ILeadConversionService
{
    Task<ConvertLeadResponse?> ConvertAsync(Guid orgId, Guid leadId);
}

public class LeadConversionService(AppDbContext db) : ILeadConversionService
{
    public async Task<ConvertLeadResponse?> ConvertAsync(Guid orgId, Guid leadId)
    {
        await db.LockAsync($"lead:{leadId}");
        var lead = await db.Leads.FirstOrDefaultAsync(l => l.OrganizationId == orgId && l.Id == leadId);
        if (lead is null) return null;
        if (lead.CustomerId is not null) throw new BusinessRuleException("This lead is already a customer.", 409);
        if (lead.Status == LeadPipeline.Lost) throw new BusinessRuleException("Reopen the lead before converting it.");

        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.OrganizationId == orgId && c.Phone == lead.ContactPhone);
        var existing = customer is not null;
        if (customer is null)
        {
            customer = new Customer
            {
                OrganizationId = orgId, Name = lead.ContactName, Phone = lead.ContactPhone,
                Email = lead.ContactEmail, Preferences = lead.Requirement
            };
            db.Customers.Add(customer);
            await SaveCustomerAsync();
        }
        else if (string.IsNullOrWhiteSpace(customer.Preferences))
            customer.Preferences = lead.Requirement;

        lead.CustomerId = customer.Id;
        lead.ConvertedAt = DateTimeOffset.UtcNow;
        db.Interactions.Add(new Interaction
        {
            OrganizationId = orgId, CustomerId = customer.Id,
            Notes = $"Converted from a lead. Source: {lead.Source ?? "not recorded"}. " +
                    $"Requirement: {lead.Requirement ?? "not recorded"}."
        });
        await db.SaveChangesAsync();
        return new(customer.Id, existing);
    }

    private async Task SaveCustomerAsync()
    {
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: "23505" })
        {
            throw new BusinessRuleException(
                "A customer with this phone number already exists. Ask your owner or admin to convert this lead.", 409);
        }
    }
}
