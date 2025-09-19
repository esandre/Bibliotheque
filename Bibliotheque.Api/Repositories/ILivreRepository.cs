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
    ValueTask<Livre> FetchOneAsync(BigInteger isbn13, CancellationToken token);

    /// <summary>
    /// Insère le livre, quitte à remplacer l'existant.
    /// </summary>
    /// <param name="livre"></param>
    /// <param name="token"></param>
    /// <returns>true if added, false if replaced</returns>
    Task<bool> AddOrReplaceAsync(Livre livre, CancellationToken token);

    /// <summary>
    /// Supprime le livre.
    /// </summary>
    /// <param name="isbn13"></param>
    /// <param name="token"></param>
    Task RemoveAsync(BigInteger isbn13, CancellationToken token);
}