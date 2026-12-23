namespace ParachuteJumper.Models;

public enum Phase { Menu, Flying, Descending, Landed, Finished }

public enum Outcome { None, Red, Yellow, Green, Missed, Forest, Mountain, Lost, TimeUp }

/// <summary>
/// The whole game, without any UI. A series is <see cref="JumpsPerSeries"/> jumps. The scene is 1000 units
/// wide and <see cref="SceneHeight"/> high (it follows the shape of the screen), y pointing down.
/// The fall always covers <see cref="FallMetres"/>, so the screen shape does not change the timing.
/// </summary>
public sealed class Game(Random? random = null)
{
    public const int JumpsPerSeries = 5;
    public const double UnitsPerMetre = 8;
    public const double FallMetres = 70;
    public const double TargetX = 500;

    // Parts of the pad's half width.
    public const double RedPart = 0.24, YellowPart = 0.58;

    // One press of left/right, and how often a held key repeats it. Together they cap how much can be corrected.
    public const double SteerStep = 4, SteerInterval = 0.2;

    // The wind never needs a jump further out than this, so there is always a right spot to jump from.
    private const double MaxDriftMetres = 52;

    private readonly Random _random = random ?? Random.Shared;
    private double _steerLeft, _steerCooldown;
    private int _held, _tapped;

    public Settings Settings { get; private set; } = Level.All[0].Settings;
    public Phase Phase { get; private set; } = Phase.Menu;
    public Outcome Outcome { get; private set; }

    public int Jump { get; private set; }
    public int Score { get; private set; }
    public int Points { get; private set; }

    /// <summary>Seconds since start, for animation, and seconds in the current phase.</summary>
    public double Clock { get; private set; }
    public double PhaseTime { get; private set; }
    public double TimeLeft { get; private set; }

    /// <summary>Wind in m/s; negative blows to the left.</summary>
    public double Wind { get; private set; } = 1.5;
    public double CloudShift { get; private set; }

    public double PlaneX { get; private set; } = 200;
    public int PlaneDirection { get; private set; } = 1;

    public double JumperX { get; private set; }
    /// <summary>1 when leaving the plane, 0 on the ground.</summary>
    public double Altitude { get; private set; }
    /// <summary>-1..1, for leaning the parachute while steering.</summary>
    public double Lean { get; private set; }

    // ---- Scene shape ----

    public double SceneHeight { get; private set; } = 600;
    /// <summary>How much wider the screen is than the scene, on each side.</summary>
    public double SideRoom { get; private set; }
    /// <summary>Tall, narrow screens get bigger figures and obstacles so they stay visible.</summary>
    public double Scale { get; private set; } = 1;

    public double GroundY => SceneHeight - 60;
    public double PlaneY => 62 * Scale;
    public double JumperY => ExitY + (GroundY - ExitY) * (1 - Altitude);
    private double ExitY => PlaneY + 30 * Scale;

    public double PadHalf => Settings.Target * UnitsPerMetre / 2;
    public double FallSeconds => FallMetres / Settings.Descent;
    public double DistanceMetres => Math.Abs(JumperX - TargetX) / UnitsPerMetre;
    public bool CanJump => Phase == Phase.Flying && PlaneX > -SideRoom && PlaneX < 1000 + SideRoom;
    private double TurnRoom => SideRoom + 90 * Scale;

    public void Resize(double width, double height)
    {
        if (width <= 0 || height <= 0) return;
        SceneHeight = Math.Clamp(1000 * height / width, 520, 2300);
        SideRoom = Math.Max(0, (SceneHeight * width / height - 1000) / 2);
        Scale = Math.Clamp(SceneHeight / 800, 1, 1.6);
    }

    // ---- Player actions ----

    public void Start(Settings settings)
    {
        Settings = settings;
        Score = 0;
        Jump = 0;
        NextJump();
    }

    public void Next()
    {
        if (Phase != Phase.Landed) return;
        if (Jump >= JumpsPerSeries) Enter(Phase.Finished);
        else NextJump();
    }

    public void ToMenu() => Enter(Phase.Menu);

    public void LeavePlane()
    {
        if (!CanJump) return;
        JumperX = PlaneX;
        Altitude = 1;
        Lean = _steerLeft = _steerCooldown = 0;
        _held = _tapped = 0;
        Enter(Phase.Descending);
    }

    /// <summary>Left (-1) or right (1) pressed: one small step, repeated until <see cref="Release"/>.</summary>
    public void Press(int direction)
    {
        if (Phase == Phase.Descending) _held = _tapped = Math.Sign(direction);
    }

    public void Release(int direction)
    {
        if (_held == Math.Sign(direction)) _held = 0;
    }

    // ---- Time ----

    public void Tick(double seconds)
    {
        // Small steps, so that a slow frame cannot pass through a tree top.
        for (var left = Math.Min(seconds, 0.25); left > 0; left -= 0.02) Step(Math.Min(left, 0.02));
    }

    private void Step(double dt)
    {
        Clock += dt;
        PhaseTime += dt;
        CloudShift += Wind * dt * 3;
        MovePlane(dt);

        if (Phase == Phase.Flying)
        {
            TimeLeft = Math.Max(0, TimeLeft - dt);
            if (TimeLeft == 0) Finish(Outcome.TimeUp, 0);
        }
        else if (Phase == Phase.Descending)
        {
            Descend(dt);
        }
    }

    private void MovePlane(double dt)
    {
        PlaneX += PlaneDirection * Settings.Plane * UnitsPerMetre * dt;
        // Out of sight: turn round and come back.
        if (PlaneX > 1000 + TurnRoom) (PlaneX, PlaneDirection) = (1000 + TurnRoom, -1);
        else if (PlaneX < -TurnRoom) (PlaneX, PlaneDirection) = (-TurnRoom, 1);
    }

    private void Descend(double dt)
    {
        _steerCooldown -= dt;
        var direction = _tapped != 0 ? _tapped : _held;
        if (direction != 0 && _steerCooldown <= 0)
        {
            _steerLeft += direction * SteerStep;
            _steerCooldown = SteerInterval;
            _tapped = 0;
        }
        // Glide through the step instead of jumping sideways.
        var steer = Math.Clamp(_steerLeft, -30 * dt, 30 * dt);
        _steerLeft -= steer;
        Lean += (Math.Clamp(_steerLeft / SteerStep, -1, 1) - Lean) * Math.Min(1, dt * 8);

        JumperX += Wind * UnitsPerMetre * dt + steer;
        Altitude = Math.Max(0, Altitude - dt / FallSeconds);

        var height = GroundY - JumperY;
        if (JumperX < -SideRoom - 40 || JumperX > 1040 + SideRoom) Finish(Outcome.Lost, 0);
        else if (Terrain.TreeTop(JumperX) * Scale > height) Finish(Outcome.Forest, 0);
        else if (Terrain.MountainTop(JumperX) * Scale > height) Finish(Outcome.Mountain, 0);
        else if (Altitude == 0) Land();
    }

    private void Land()
    {
        var (outcome, points) = (Math.Abs(JumperX - TargetX) / PadHalf) switch
        {
            <= RedPart => (Outcome.Red, 50),
            <= YellowPart => (Outcome.Yellow, 20),
            <= 1 => (Outcome.Green, 10),
            _ => (Outcome.Missed, 0),
        };
        Finish(outcome, points);
    }

    private void Finish(Outcome outcome, int points)
    {
        Outcome = outcome;
        Points = points;
        Score += points;
        Enter(Phase.Landed);
    }

    private void NextJump()
    {
        Jump++;
        Outcome = Outcome.None;
        Points = 0;
        var strongest = Math.Min(Settings.Wind, MaxDriftMetres / FallSeconds);
        Wind = strongest * (0.55 + 0.45 * _random.NextDouble()) * (_random.Next(2) == 0 ? -1 : 1);
        PlaneDirection = _random.Next(2) == 0 ? -1 : 1;
        PlaneX = PlaneDirection > 0 ? -TurnRoom : 1000 + TurnRoom;
        // Always long enough for one full pass, however slow the plane is set.
        TimeLeft = Math.Max(Settings.Time, (1000 + 2 * TurnRoom) / (Settings.Plane * UnitsPerMetre));
        Enter(Phase.Flying);
    }

    private void Enter(Phase phase)
    {
        Phase = phase;
        PhaseTime = 0;
    }
}
