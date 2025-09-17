using System.Numerics;
using Bibliotheque.Api.Controllers.Contracts;
using Bibliotheque.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Bibliotheque.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class LivreController : ControllerBase
{
    private readonly ILivreRepository _livreRepository;

    public LivreController(ILivreRepository livreRepository)
    {
        _livreRepository = livreRepository;
    }

    [HttpGet(Name = "GetLivre")]
    [Route("{isbn13}")]
    public async Task<LivreOutputContract> GetAsync(BigInteger isbn13, CancellationToken token)
    {
        var livre = await _livreRepository.FetchLivreAsync(isbn13, token);
        return new LivreOutputContract(livre.ISBN13.ToString());
    }
}