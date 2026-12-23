namespace ParachuteJumper.Models;

/// <summary>
/// The two obstacles, in scene units: x runs 0-1000 across the scene (and beyond, on wide screens) and
/// heights are above the ground. The scene draws these same shapes, so what you see is what you hit.
/// </summary>
public static class Terrain
{
    public readonly record struct Tree(double X, double Height, double HalfWidth);

    public const double ForestEdge = 240;
    public const double MountainEdge = 768;

    public static readonly Tree[] Trees = PlantTrees();

    public static readonly (double X, double Height)[] Ridge =
    [
        (MountainEdge, 0), (800, 38), (828, 62), (856, 128), (884, 158), (918, 215), (946, 176), (975, 188),
        (1010, 120), (1050, 90), (1120, 60), (1250, 40), (1700, 30),
    ];

    public static double TreeTop(double x)
    {
        var top = 0.0;
        foreach (var tree in Trees)
            top = Math.Max(top, tree.Height * (1 - Math.Abs(x - tree.X) / tree.HalfWidth));
        return top;
    }

    public static double MountainTop(double x)
    {
        for (var i = 1; i < Ridge.Length; i++)
        {
            var (a, b) = (Ridge[i - 1], Ridge[i]);
            if (x >= a.X && x <= b.X)
                return a.Height + (b.Height - a.Height) * (x - a.X) / (b.X - a.X);
        }
        return 0;
    }

    private static Tree[] PlantTrees()
    {
        // Fixed pseudo-random sizes: the forest looks natural but is the same every time.
        static double Noise(double n) { var v = Math.Abs(Math.Sin(n * 12.9898) * 43758.5453); return v - Math.Floor(v); }

        var trees = new List<Tree>();
        var i = 0;
        for (var x = -620.0; x < ForestEdge - 20; x += 17, i++)
            trees.Add(new(x + 6 * Noise(i + 0.5), 66 + 52 * Noise(i), 17 + 6 * Noise(i + 0.25)));
        return [.. trees];
    }
}
