using Bibliotheque.Api.Controllers.Contracts;
using Bibliotheque.Api.Repositories;
using Bibliotheque.Domain;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Numerics;

namespace Bibliotheque.Api.Controllers;

[ApiController]
[Route("[controller]/{isbn13}")]
public class LivreController : ControllerBase
{
    private readonly ILivreRepository _livreRepository;

    public LivreController(ILivreRepository livreRepository)
    {
        _livreRepository = livreRepository;
    }

    [HttpGet("", Name = "GetLivre")]
    public async Task<LivreOutputContract> GetAsync(BigInteger isbn13, CancellationToken token)
    {
        var livre = await _livreRepository.FetchOneAsync(isbn13, token);
        return new LivreOutputContract(livre.ISBN13.ToString());
    }

    [HttpDelete("", Name = "DeleteLivre")]
    public async Task DeleteAsync(BigInteger isbn13, CancellationToken token)
    {
        await _livreRepository.RemoveAsync(isbn13, token);
        Response.StatusCode = (int) HttpStatusCode.NoContent;
    }

    [HttpPut("", Name = "PutLivre")]
    public async Task PutAsync([FromRoute] BigInteger isbn13, [FromBody] LivreInputDataContract body, CancellationToken token)
    {
        var livre = new Livre(isbn13, body.Titre, body.Auteur, body.DatePublication, body.Resume, Genre.Parse(body.Genre));
        var isAdded = await _livreRepository.AddOrReplaceAsync(livre, token);
        Response.StatusCode = (int) (isAdded ? HttpStatusCode.Created : HttpStatusCode.Accepted);
    }
}