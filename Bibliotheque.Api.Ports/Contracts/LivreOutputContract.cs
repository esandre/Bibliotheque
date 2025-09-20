namespace Bibliotheque.Api.Ports.Contracts;

public record LivreOutputContract(ulong ISBN13, string Titre, string Auteur, DateOnly DatePublication, string Resume, string Genre);