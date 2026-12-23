using ParachuteJumper.Models;

var failed = 0;
void Check(bool ok, string what)
{
    if (!ok) failed++;
    Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {what}");
}

// Flies until the plane is at x (or the time is up), jumps and falls, optionally steering.
static Game Drop(Settings settings, int seed, Func<Game, double> spot, Func<Game, int>? steer = null, (double W, double H)? screen = null)
{
    var game = new Game(new Random(seed));
    if (screen is { } s) game.Resize(s.W, s.H);
    game.Start(settings);
    var x = spot(game);
    while (game.Phase == Phase.Flying)
    {
        if (Math.Abs(game.PlaneX - x) < 6) game.LeavePlane();
        else game.Tick(0.01);
    }
    while (game.Phase == Phase.Descending)
    {
        if (steer is not null) { game.Release(1); game.Release(-1); game.Press(steer(game)); }
        game.Tick(0.016);
    }
    return game;
}
static double Ideal(Game g) => Game.TargetX - g.Wind * g.FallSeconds * Game.UnitsPerMetre;

(double, double)[] screens = [(1000, 600), (1920, 800), (375, 560), (375, 676), (800, 250)];
foreach (var level in Level.All)
{
    foreach (var screen in screens)
    {
        var drops = Enumerable.Range(0, 40).Select(seed => Drop(level.Settings, seed, Ideal, screen: screen)).ToList();
        Check(drops.All(g => g.Outcome == Outcome.Red && g.Score == 50), $"{level.Name} {screen}: the right spot gives red without steering");
        Check(drops.All(g => Ideal(g) is > 50 and < 950), $"{level.Name} {screen}: the right spot is on the screen");
    }
    Check(Level.NameOf(level.Settings with { }) == level.Name, $"{level.Name} is recognised by its settings");
}

var easy = Level.All[0].Settings;
var still = easy with { Wind = 0 };
Outcome At(double x) => Drop(still, 1, _ => x).Outcome;
Check(At(500) == Outcome.Red, "centre is red");
Check(At(500 + 140 * 0.4) == Outcome.Yellow, "yellow zone");
Check(At(500 - 140 * 0.8) == Outcome.Green, "green zone");
Check(At(700) == Outcome.Missed, "outside the pad misses");
Check(At(120) == Outcome.Forest, "forest is an obstacle");
Check(At(918) == Outcome.Mountain, "mountain is an obstacle");

var steered = Drop(still, 1, _ => 420, g => g.JumperX < 498 ? 1 : 0);
Check(steered.Outcome == Outcome.Red, "steering corrects a jump that was 10 m off");

var tap = new Game(new Random(1));
tap.Start(still);
while (!tap.CanJump || tap.PlaneX is < 400 or > 600) tap.Tick(0.01);
tap.LeavePlane();
var from = tap.JumperX;
tap.Press(1); tap.Release(1);
for (var i = 0; i < 60; i++) tap.Tick(0.016);
Check(Math.Abs(tap.JumperX - from - Game.SteerStep) < 0.01, "one tap is one small step");

var idle = new Game(new Random(3));
idle.Start(easy);
var directions = new HashSet<int>();
var seconds = 0.0;
while (idle.Phase == Phase.Flying) { directions.Add(idle.PlaneDirection); idle.Tick(0.02); seconds += 0.02; }
Check(directions.Count == 2, "the plane comes back the other way");
Check(idle.Outcome == Outcome.TimeUp && Math.Abs(seconds - easy.Time) < 0.1, "not jumping ends the jump when time is up");

for (var i = 0; i < 20 && idle.Phase != Phase.Finished; i++)
{
    idle.Next();
    while (idle.Phase == Phase.Flying) idle.Tick(0.2);
}
Check(idle.Phase == Phase.Finished && idle.Jump == Game.JumpsPerSeries, "a series is five jumps");

var extreme = Drop(new(8, 8, 3, 10, 10), 5, Ideal);
Check(extreme.Outcome == Outcome.Red, "extreme custom settings can still be solved");

Console.WriteLine($"{failed} failed");
return failed;
