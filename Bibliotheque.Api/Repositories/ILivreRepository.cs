using System.Numerics;
using Bibliotheque.Domain;

namespace Bibliotheque.Api.Repositories;

public interface ILivreRepository
{
    /// <summary>
    /// Renvoie le livre ayant cet ISBN s'il est connu.
    /// </summary>
    /// <param name="isbn13"></param>
    /// <param name="token"></param>
    /// <returns>Un livre</returns>
    /// <exception cref="KeyNotFoundException">ISBN inconnu.</exception>
    ValueTask<Livre> FetchLivreAsync(BigInteger isbn13, CancellationToken token);

    Task<bool> AddOrReplaceAsync(Livre livre, CancellationToken token);
}