using Bibliotheque.Api.Abstractions.Repositories;
using Bibliotheque.Domain;

namespace Bibliotheque.Adapter.EntityFramework;

internal class EntityFrameworkLivreRepository : ILivreRepository
{
    private readonly BibliothequeDbContext _dbContext;

    public EntityFrameworkLivreRepository(BibliothequeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<Livre> FetchOneAsync(ulong isbn13, CancellationToken token)
    {
        var found = await _dbContext.Livres.FindAsync([(long) isbn13], token);
        return found ?? throw new KeyNotFoundException($"Key not found : {isbn13}");
    }

    public async Task<bool> AddOrReplaceAsync(Livre livre, CancellationToken token)
    {
        var created = false;
        var found = await _dbContext.Livres.FindAsync([(long) livre.ISBN13], token);

        if (found != null)
            _dbContext.Livres.Remove(found);
        else created = true;

        _dbContext.Livres.Add(livre);
        await _dbContext.SaveChangesAsync(token);

        return created;
    }

    public async Task RemoveAsync(ulong isbn13, CancellationToken token)
    {
        var found = await _dbContext.Livres.FindAsync([(long) isbn13], token);
        if(found == null) return;

        _dbContext.Remove(found);
        await _dbContext.SaveChangesAsync(token);
    }
}