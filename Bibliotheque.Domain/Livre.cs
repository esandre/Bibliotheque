using System.Numerics;

namespace Bibliotheque.Domain;

public class Livre : IEquatable<Livre>
{
    public Livre(BigInteger isbn13, string titre, string auteur, DateOnly datePublication, string résumé, Genre genre)
    {
        ISBN13 = isbn13;
        Titre = titre;
        Auteur = auteur;
        DatePublication = datePublication;
        Résumé = résumé;
        Genre = genre;
    }

    public BigInteger ISBN13 { get; }
    public string Titre { get; }
    public string Auteur { get; }
    public DateOnly DatePublication { get; }
    public string Résumé { get; }
    public Genre Genre { get; }

    public bool Equals(Livre? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return ISBN13.Equals(other.ISBN13);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Livre)obj);
    }

    public override int GetHashCode() => ISBN13.GetHashCode();

    public static bool operator ==(Livre? left, Livre? right) => Equals(left, right);

    public static bool operator !=(Livre? left, Livre? right) => !Equals(left, right);
}