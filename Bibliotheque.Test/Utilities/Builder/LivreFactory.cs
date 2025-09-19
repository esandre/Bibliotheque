using System.Numerics;
using Bibliotheque.Domain;

namespace Bibliotheque.Test.Utilities.Builder;

internal static class LivreFactory
{
    public static Livre Stub => new (BigInteger.Zero, string.Empty, string.Empty, DateOnly.MinValue, string.Empty, Genre.Art);
}