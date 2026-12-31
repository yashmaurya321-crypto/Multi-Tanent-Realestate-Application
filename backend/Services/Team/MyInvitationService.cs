using backend.Data;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class MyInvitationService(AppDbContext db) : IMyInvitationService
{
    public Task<List<MyInvitationDto>> ListAsync() => db.Database.SqlQuery<MyInvitationDto>(
        $"""
         select id as "Id", agency_name as "AgencyName", organization_name as "OrganizationName",
                role as "Role", expires_at as "ExpiresAt"
         from public.my_invitations()
         """).ToListAsync();

    public Task AcceptAsync(Guid id) =>
        db.Database.ExecuteSqlAsync($"select public.accept_invitation({id})");
}
