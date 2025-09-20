using System.Text;

namespace Bibliotheque.Test.Utilities;

internal static class RandomExtensions
{
    public static ulong NextUInt64(this Random random)
    {
        var buffer = new byte[8];
        Random.Shared.NextBytes(buffer);
        return BitConverter.ToUInt64(buffer);
    }

    public static string NextString(this Random random)
    {
        var encoding = Encoding.Default;
        var buffer = new byte[128];
        Random.Shared.NextBytes(buffer);
        return encoding.GetString(buffer);
    }

    public static DateOnly NextDateOnly(this Random random)
    {
        var dayNumber = Random.Shared.Next(0, DateOnly.MaxValue.DayNumber);
        return DateOnly.FromDayNumber(dayNumber);
    }

    public static T PickOne<T>(this Random random, IReadOnlyList<T> elements)
    {
        var index = Random.Shared.Next(0, elements.Count);
        return elements[index];
    }
}