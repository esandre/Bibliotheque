using Bibliotheque.Domain;

namespace Bibliotheque.Api.Abstractions.Repositories;

public interface ILivreRepository
{
    /// <summary>
    /// Renvoie le livre ayant cet ISBN s'il est connu.
    /// </summary>
    /// <exception cref="KeyNotFoundException">ISBN inconnu.</exception>
    ValueTask<Livre> FetchOneAsync(ulong isbn13, CancellationToken token);

    /// <summary>
    /// Insère le livre, quitte à remplacer l'existant.
    /// </summary>
    /// <returns>true if added, false if replaced</returns>
    Task<bool> AddOrReplaceAsync(Livre livre, CancellationToken token);

    /// <summary>
    /// Supprime le livre.
    /// </summary>
    Task RemoveAsync(ulong isbn13, CancellationToken token);

    /// <summary>
    /// Renvoie tous les livres présents
    /// </summary>
    Task<IEnumerable<Livre>> FetchAllAsync(CancellationToken token);
}