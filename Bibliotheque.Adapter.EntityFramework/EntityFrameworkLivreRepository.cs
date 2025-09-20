using Bibliotheque.Api.Abstractions.Repositories;
using Bibliotheque.Domain;
using Microsoft.EntityFrameworkCore;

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

    public async Task<IEnumerable<Livre>> FetchAllAsync(CancellationToken token) 
        => await _dbContext.Livres
            .Select(livreDto => (Livre) livreDto)
            .ToArrayAsync(cancellationToken: token);
}