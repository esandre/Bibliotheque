namespace Bibliotheque.Api.Controllers.Contracts;

public record LivreInputDataContract(
    string Titre, 
    string Auteur,
    DateOnly DatePublication,
    string Resume,
    string Genre);