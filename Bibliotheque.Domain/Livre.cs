using System.Numerics;

namespace Bibliotheque.Domain;

public class Livre
{
    public Livre(BigInteger isbn13)
    {
        ISBN13 = isbn13;
    }

    public BigInteger ISBN13 { get; }
}