using System.Numerics;
using Bibliotheque.Domain;

namespace Bibliotheque.Test.Utilities.Builder;

internal static class LivreFactory
{
    public static Livre Stub => new (BigInteger.Zero, string.Empty, string.Empty, DateOnly.MinValue, string.Empty, Genre.Art);
    public static Livre Example => new (
        9783836572613, 
        "Codices Illustres", 
        "Ingo F. WALTHER ; Norbert WOLF", 
        DateOnly.Parse("2018-05-10"), 
        "These paradigms of miniature painting from the fourth century to 1600 are worth millions, typically tucked away in private collections or closely guarded archives—until now. Discover some of the most beautiful and important manuscripts from the Middle Ages in this collection of brilliant large-format reproductions, complete with a 36-page appendix.", 
        Genre.Art);

    public static Livre RandomValid => new (
        Random.Shared.NextInt64(),
        Random.Shared.NextString(),
        Random.Shared.NextString(),
        Random.Shared.NextDateOnly(),
        Random.Shared.NextString(),
        Random.Shared.PickOne([Genre.Art, Genre.Roman, Genre.Science, Genre.Théâtre])
    );
}