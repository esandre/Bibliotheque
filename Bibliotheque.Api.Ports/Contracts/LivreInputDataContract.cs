namespace Bibliotheque.Api.Ports.Contracts;

public record LivreInputDataContract(
    string Titre, 
    string Auteur,
    DateOnly DatePublication,
    string Resume,
    string Genre);