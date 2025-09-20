using Bibliotheque.Api.Controllers.Contracts;
using Bibliotheque.Domain;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Bibliotheque.Api.Abstractions.Repositories;

namespace Bibliotheque.Api.Controllers;

[ApiController]
[Route("[controller]/")]
public class LivresController : ControllerBase
{
    private readonly ILivreRepository _livreRepository;

    public LivresController(ILivreRepository livreRepository)
    {
        _livreRepository = livreRepository;
    }

    [HttpGet("", Name = "GetLivres")]
    public async Task<IEnumerable<LivreOutputContract>> GetAsync(CancellationToken token)
    {
        var livres = await _livreRepository.FetchAllAsync(token);
        return livres.Select(livre => new LivreOutputContract(livre.ISBN13, livre.Titre, livre.Auteur,
            livre.DatePublication, livre.Résumé, livre.Genre.ToString()));
    }

    [HttpGet("{isbn13}", Name = "GetLivre")]
    public async Task<LivreOutputContract> GetAsync(ulong isbn13, CancellationToken token)
    {
        var livre = await _livreRepository.FetchOneAsync(isbn13, token);
        return new LivreOutputContract(livre.ISBN13, livre.Titre, livre.Auteur, livre.DatePublication, livre.Résumé, livre.Genre.ToString());
    }

    [HttpDelete("{isbn13}", Name = "DeleteLivre")]
    public async Task DeleteAsync(ulong isbn13, CancellationToken token)
    {
        await _livreRepository.RemoveAsync(isbn13, token);
        Response.StatusCode = (int) HttpStatusCode.NoContent;
    }

    [HttpPut("{isbn13}", Name = "PutLivre")]
    public async Task PutAsync([FromRoute] ulong isbn13, [FromBody] LivreInputDataContract body, CancellationToken token)
    {
        var livre = new Livre(isbn13, body.Titre, body.Auteur, body.DatePublication, body.Resume, Genre.Parse(body.Genre));
        var isAdded = await _livreRepository.AddOrReplaceAsync(livre, token);
        Response.StatusCode = (int) (isAdded ? HttpStatusCode.Created : HttpStatusCode.Accepted);
    }
}