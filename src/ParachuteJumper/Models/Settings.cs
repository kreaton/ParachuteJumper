namespace ParachuteJumper.Models;

/// <summary>Everything that makes a jump easy or hard. Speeds in m/s, sizes in metres, time in seconds.</summary>
/// <param name="Wind">Strongest wind; each jump gets 55-100 % of it, from a random side.</param>
/// <param name="Plane">Speed of the plane.</param>
/// <param name="Descent">Speed of the parachutist going down; constant all the way.</param>
/// <param name="Target">Width of the whole landing pad (green edge to green edge).</param>
/// <param name="Time">Time to jump within.</param>
public sealed record Settings(double Wind, double Plane, double Descent, double Target, double Time);

public sealed record Level(string Name, Settings Settings)
{
    public const string Custom = "Custom";

    public static readonly Level[] All =
    [
        new("Easy", new(2.5, 14, 5, 35, 40)),
        new("Medium", new(4, 19, 6, 27, 30)),
        new("Hard", new(5.5, 25, 7.5, 20, 22)),
        new("Expert", new(6.5, 32, 9, 14, 15)),
    ];

    /// <summary>The preset with exactly these settings, or "Custom".</summary>
    public static string NameOf(Settings settings) =>
        All.FirstOrDefault(l => l.Settings == settings)?.Name ?? Custom;
}
