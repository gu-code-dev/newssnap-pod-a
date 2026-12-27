using System.Buffers.Text;
using System.Globalization;
using System.Text;

namespace NewsSnap.Application.Feed;

// The position of the last story on a page: newest first, Id breaks ties.
public sealed record FeedCursor(DateTimeOffset ReadyAt, Guid Id)
{
    private const int MaxLength = 100;

    public string Encode()
    {
        var raw = string.Create(CultureInfo.InvariantCulture, $"{ReadyAt.UtcTicks}|{Id:N}");
        return Base64Url.EncodeToString(Encoding.UTF8.GetBytes(raw));
    }

    public static bool TryDecode(string? value, out FeedCursor? cursor)
    {
        cursor = null;
        if (string.IsNullOrEmpty(value) || value.Length > MaxLength || !Base64Url.IsValid(value))
        {
            return false;
        }

        var parts = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(value)).Split('|');
        if (parts.Length != 2
            || !long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var ticks)
            || ticks > DateTimeOffset.MaxValue.UtcTicks
            || !Guid.TryParseExact(parts[1], "N", out var id))
        {
            return false;
        }

        cursor = new FeedCursor(new DateTimeOffset(ticks, TimeSpan.Zero), id);
        return true;
    }
}