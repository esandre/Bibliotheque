using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Bibliotheque.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Adapter.EntityFramework.Schema;

[Table("Livres")]
[PrimaryKey(nameof(ISBN13))]
internal class LivreDto
{
    [Required]
    public required long ISBN13 { get; init; }

    [Required]
    [StringLength(255)]
    public required string Titre { get; init; }

    [Required]
    [StringLength(255)]
    public required string Auteur { get; init; }

    [Required]
    public required DateOnly DatePublication { get; init; }

    [Required]
    [StringLength(4096)]
    public required string Resume { get; init; }

    [Required]
    public required Genre Genre { get; init; }

    public static implicit operator Livre(LivreDto dto) 
        => new(Convert.ToUInt64(dto.ISBN13), dto.Titre, dto.Auteur, dto.DatePublication, dto.Resume, Domain.Genre.Parse(dto.Genre.ToString()));

    public static implicit operator LivreDto(Livre entity)
    {
        return new LivreDto
        {
            ISBN13 = Convert.ToInt64(entity.ISBN13),
            Auteur = entity.Auteur,
            DatePublication = entity.DatePublication,
            Genre = Enum.Parse<Genre>(entity.Genre.ToString(), true),
            Resume = entity.Résumé,
            Titre = entity.Titre
        };
    }
}

internal enum Genre : byte
{
    Roman,
    Theatre,
    Art,
    Science
}