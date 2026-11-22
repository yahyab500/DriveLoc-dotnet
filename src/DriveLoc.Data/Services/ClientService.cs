using DriveLoc.Core.Common;
using DriveLoc.Core.Entities;
using DriveLoc.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data.Services;

public class ClientService : EfCrudService<Client>, IClientService
{
    public ClientService(IDbContextFactory<AppDbContext> dbFactory) : base(dbFactory) { }

    protected override IQueryable<Client> ApplySearch(IQueryable<Client> query, string search)
    {
        return query.Where(c => c.Nom.ToLower().Contains(search)
                             || c.Prenom.ToLower().Contains(search)
                             || c.Cin.ToLower().Contains(search)
                             || c.Telephone.Contains(search));
    }

    protected override async Task<string?> ValidateAsync(AppDbContext db, Client client, CancellationToken ct)
    {
        client.Email = client.Email.Trim().ToLower();
        client.Cin = client.Cin.Trim().ToUpper();

        if (await db.Clients.AnyAsync(c => c.Cin == client.Cin && c.Id != client.Id, ct))
            return ErrorKeys.CinDuplique;

        if (await db.Clients.AnyAsync(c => c.Email == client.Email && c.Id != client.Id, ct))
            return ErrorKeys.EmailDuplique;

        return null;
    }

    public async Task<Client?> GetByUserIdAsync(string identityUserId, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);
        return await db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.UserId == identityUserId, ct);
    }
}
