using Barbershop.Api.Contracts;

namespace Barbershop.Api.Services;

public static class ShopSchedule
{
    public const string TimeZoneId = "Europe/Athens";
    private static readonly (DayOfWeek First, DayOfWeek Last, TimeOnly Open, TimeOnly Close)[] Ranges =
    [
        (DayOfWeek.Tuesday, DayOfWeek.Friday, new(9, 0), new(20, 0)),
        (DayOfWeek.Saturday, DayOfWeek.Saturday, new(9, 0), new(18, 0))
    ];

    public static (TimeOnly OpensAt, TimeOnly ClosesAt)? Hours(DayOfWeek day)
    {
        foreach (var range in Ranges)
        {
            if (day >= range.First && day <= range.Last)
                return (range.Open, range.Close);
        }
        return null;
    }

    // Monday through Sunday. Null times indicate a closed day.
    public static IReadOnlyList<OpeningDay> Week { get; } = Enumerable.Range(0, 7).Select(offset =>
    {
        var day = (DayOfWeek)((offset + 1) % 7);
        var hours = Hours(day);
        return new OpeningDay(day.ToString(), hours?.OpensAt.ToString("HH:mm",
            System.Globalization.CultureInfo.InvariantCulture), hours?.ClosesAt.ToString("HH:mm",
            System.Globalization.CultureInfo.InvariantCulture));
    }).ToArray();
}
