using System.Globalization;

namespace ParachuteJumper;

/// <summary>The two languages of the app. Each text is written in both, right where it is used.</summary>
public static class Language
{
    /// <summary>Set at start-up from the address (?lang=da), the last choice or the browser's language.</summary>
    public static bool Danish { get; set; }

    public static string Code => Danish ? "da" : "en";

    public static string T(string english, string danish) => Danish ? danish : english;

    /// <summary>A number with the language's decimal mark.</summary>
    public static string N(double value, string format = "0.#")
    {
        var text = value.ToString(format, CultureInfo.InvariantCulture);
        return Danish ? text.Replace('.', ',') : text;
    }
}
