namespace Bibliotheque.Domain;

public readonly struct Genre : IEquatable<Genre>
{
    private readonly string _reference;

    public static Genre Roman { get; } = new ("roman");
    public static Genre Théâtre { get; } = new ("theatre");
    public static Genre Science { get; } = new ("science");
    public static Genre Art { get; } = new ("art");

    public static Genre[] All => [Roman, Théâtre, Science, Art]; 

    private Genre(string reference)
    {
        _reference = reference;
    }

    public bool Equals(Genre other) => _reference == other._reference;

    public override bool Equals(object? obj) => obj is Genre other && Equals(other);

    public override int GetHashCode() => _reference.GetHashCode();

    public static bool operator ==(Genre left, Genre right) => left.Equals(right);

    public static bool operator !=(Genre left, Genre right) => !left.Equals(right);

    public override string ToString() => _reference;

    public static Genre Parse(string reference)
    {
        switch (reference.ToLowerInvariant())
        {
            case "art":
                return Art;
            case "theatre":
                return Théâtre;
            case "roman":
                return Roman;
            case "science":
                return Science;
            default:
                throw new ArgumentOutOfRangeException(nameof(reference), reference, "Not a valid Genre");
        }
    }
}