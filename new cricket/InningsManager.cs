using System;
using System.Collections.Generic;

static class InningsManager
{
    public static Random Random = new Random();

    public static Score PlayInnings(Team battingTeam, Team bowlingTeam, int target = -1)
    {
        // Reset stats before innings
        battingTeam.ResetPlayerStats();
        bowlingTeam.ResetPlayerStats();

        Console.WriteLine($"\n🔹 {battingTeam.Name} INNINGS 🔹");

        // Show target if chasing
        if (target > 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n🎯 Target for {battingTeam.Name}: {target} runs");
            Console.ResetColor();
        }

        int totalRuns = 0;
        int wickets = 0;
        int totalOvers = 3;

        List<Player> batsmen = battingTeam.Players;
        List<Player> bowlers = bowlingTeam.Players;

        int strikerIndex = 0;
        int nonStrikerIndex = 1;
        int nextBatsmanIndex = 2;
        int lastBowlerIndex = -1;

        for (int over = 1; over <= totalOvers && wickets < 7; over++)
        {
            int bowlerIndex = SelectBowler(bowlers, lastBowlerIndex);
            Player bowler = bowlers[bowlerIndex];
            lastBowlerIndex = bowlerIndex;

            int overRuns = 0;
            int overWickets = 0;
            int overWides = 0;
            int overNoBalls = 0;

            Console.WriteLine($"\nOVER {over} - Bowler: {bowler.Name}");
            int balls = 0;

            while (balls < 6 && wickets < 7)
            {
                Console.ReadLine(); // wait for Enter
                int[] outcomes = { 0, 1, 2, 3, 4, 6, -1, -2, -3 };
                int outcome = outcomes[Random.Next(outcomes.Length)];
                Player striker = batsmen[strikerIndex];

                if (outcome == -2) // Wicket
                {
                    wickets++;
                    overWickets++;
                    striker.Out = true;
                    striker.Balls++;
                    bowler.Wickets++;
                    balls++;

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"💥 WICKET! {striker.Name} OUT");
                    Console.ResetColor();

                    if (nextBatsmanIndex < batsmen.Count)
                        strikerIndex = nextBatsmanIndex++;
                }
                else if (outcome == -1) // Wide
                {
                    totalRuns++;
                    overRuns++;
                    bowler.RunsConceded++;
                    bowler.Wides++;
                    bowler.Extras++;
                    overWides++;

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Wide ball (+1)");
                    Console.ResetColor();
                    // balls not counted
                }
                else if (outcome == -3) // No Ball
                {
                    totalRuns++;
                    overRuns++;
                    bowler.RunsConceded++;
                    bowler.NoBalls++;
                    bowler.Extras++;
                    overNoBalls++;

                    int[] runOptions = { 0, 1, 2, 3, 4, 6 };
                    int extraRuns = runOptions[Random.Next(runOptions.Length)];

                    Console.ForegroundColor = ConsoleColor.Blue;
                    if (extraRuns > 0)
                    {
                        totalRuns += extraRuns;
                        overRuns += extraRuns;
                        striker.Runs += extraRuns;
                        bowler.RunsConceded += extraRuns;
                        Console.WriteLine($"No Ball! +1 run, {striker.Name} scores {extraRuns} run(s) off it.");

                        if (extraRuns % 2 != 0)
                        {
                            int temp = strikerIndex;
                            strikerIndex = nonStrikerIndex;
                            nonStrikerIndex = temp;
                        }
                    }
                    else
                    {
                        Console.WriteLine("No Ball! +1 run, no runs scored off the bat.");
                    }
                    Console.ResetColor();
                    // ball not counted
                }
                else // Normal runs
                {
                    int runs = outcome == 5 ? 6 : outcome;
                    totalRuns += runs;
                    overRuns += runs;
                    striker.Runs += runs;
                    striker.Balls++;
                    bowler.RunsConceded += runs;
                    balls++;

                    Console.WriteLine($"{striker.Name} scores {runs} run(s)");

                    if (runs % 2 != 0)
                    {
                        int temp = strikerIndex;
                        strikerIndex = nonStrikerIndex;
                        nonStrikerIndex = temp;
                    }
                }

                // Check if target reached
                if (target > 0 && totalRuns >= target)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n🏏 {battingTeam.Name} has reached the target! 🎉");
                    Console.ResetColor();
                    return new Score { Runs = totalRuns, Wickets = wickets };
                }
            }

            // Swap strike at end of over
            int tempOver = strikerIndex;
            strikerIndex = nonStrikerIndex;
            nonStrikerIndex = tempOver;

            // Over summary
            Console.WriteLine(
                $"End of Over {over}: {totalRuns}/{wickets} | " +
                $"{bowler.Name} - Runs: {overRuns}, Wkts: {overWickets}, Wides: {overWides}, NoBalls: {overNoBalls}"
            );
        }

        PrintBattingCard(battingTeam);
        PrintBowlingCard(bowlingTeam);

        return new Score { Runs = totalRuns, Wickets = wickets };
    }

    private static int SelectBowler(List<Player> bowlers, int lastBowlerIndex)
    {
        List<Player> eligibleBowlers = bowlers.FindAll(p => p.Role == PlayerRole.Bowler || p.Role == PlayerRole.AllRounder);

        while (true)
        {
            Console.WriteLine("\nSelect Bowler (no consecutive overs):");

            List<Player> displayBowlers = new List<Player>();
            foreach (var b in eligibleBowlers)
            {
                int idx = bowlers.IndexOf(b);
                if (idx != lastBowlerIndex)
                    displayBowlers.Add(b);
            }

            for (int i = 0; i < displayBowlers.Count; i++)
                Console.WriteLine($"{i + 1}. {displayBowlers[i].Name} ({displayBowlers[i].Role})");

            Console.Write("Enter choice: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("❌ Enter a valid number.");
                continue;
            }

            int selectedDisplayIndex = choice - 1;
            if (selectedDisplayIndex < 0 || selectedDisplayIndex >= displayBowlers.Count)
            {
                Console.WriteLine("❌ Invalid bowler number.");
                continue;
            }

            Player selectedBowler = displayBowlers[selectedDisplayIndex];
            return bowlers.IndexOf(selectedBowler);
        }
    }

    private static void PrintBattingCard(Team team)
    {
        Console.WriteLine($"\n📋 Batting Scorecard - {team.Name}");
        foreach (var p in team.Players)
            Console.WriteLine($"{p.Name} [{p.Role}] - {p.Runs}({p.Balls}) {(p.Out ? "OUT" : "NOT OUT")}");
    }

    private static void PrintBowlingCard(Team team)
    {
        Console.WriteLine($"\n📋 Bowling Scorecard - {team.Name}");
        foreach (var p in team.Players)
            Console.WriteLine($"{p.Name} [{p.Role}] - Runs: {p.RunsConceded}, Wickets: {p.Wickets}, Wides: {p.Wides}, NoBalls: {p.NoBalls}, Extras: {p.Extras}");
    }
}
