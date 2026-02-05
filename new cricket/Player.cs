enum PlayerRole
{
    Batsman,
    Bowler,
    AllRounder
}

class Player
{
    public string Name;

    // ✅ Role
    public PlayerRole Role;

    // Batting
    public int Runs;
    public int Balls;
    public bool Out;

    // Bowling
    public int RunsConceded;
    public int Wickets;
    public int Wides;
    public int NoBalls;   // ✅ Track number of no balls
    public int Extras;    // ✅ Total extras bowled by this player (wide + no ball)

    // ✅ Existing constructor (NO BREAKING CHANGE)
    public Player(string name)
    {
        Name = name;
        Role = PlayerRole.Batsman; // default role
    }

    // ✅ NEW constructor (optional use)
    public Player(string name, PlayerRole role)
    {
        Name = name;
        Role = role;
    }

    // ✅ Reset stats for next match/innings
    public void ResetStats()
    {
        // Batting
        Runs = 0;
        Balls = 0;
        Out = false;

        // Bowling
        RunsConceded = 0;
        Wickets = 0;
        Wides = 0;
        NoBalls = 0;
        Extras = 0;
    }
}
