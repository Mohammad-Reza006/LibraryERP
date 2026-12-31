using System.Globalization;

namespace LibraryERP.Web.Infrastructure;

/// <summary>
/// Formats values using the request's current culture, with Persian (Arabic-
/// Indic) digits when the culture is fa-IR. .NET's number formatting does not
/// apply NumberFormatInfo.NativeDigits to ToString() output, so digits are
/// transliterated explicitly here.
/// </summary>
public static class LocalizedFormat
{
    private static readonly char[] PersianDigits =
    {
        '\u06F0', '\u06F1', '\u06F2', '\u06F3', '\u06F4',
        '\u06F5', '\u06F6', '\u06F7', '\u06F8', '\u06F9'
    };

    public static string DateTime(DateTime value)
    {
        var culture = CultureInfo.CurrentCulture;
        var pattern = IsPersian(culture) ? "yyyy/MM/dd HH:mm" : "yyyy-MM-dd HH:mm";
        return IsPersian(culture) ? ToNativeDigits(value.ToString(pattern, culture)) : value.ToString(pattern, culture);
    }

    public static string Number<T>(T value) where T : IFormattable
    {
        var culture = CultureInfo.CurrentCulture;
        var text = value.ToString(null, culture);
        return IsPersian(culture) ? ToNativeDigits(text) : text;
    }

    private static bool IsPersian(CultureInfo culture) =>
        string.Equals(culture.TwoLetterISOLanguageName, "fa", StringComparison.OrdinalIgnoreCase);

    private static string ToNativeDigits(string value)
    {
        var chars = value.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] >= '0' && chars[i] <= '9')
            {
                chars[i] = PersianDigits[chars[i] - '0'];
            }
        }
        return new string(chars);
    }
}