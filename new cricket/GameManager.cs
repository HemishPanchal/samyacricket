using System;

class GameManager
{
    public void StartTournament()
    {
        Console.WriteLine("🏏 CRICKET GAME – 2 INNINGS FORMAT 🏏\n");

        Team teamA = new Team("USA");
        Team teamB = new Team("INDIA");
        Team teamC = new Team("Australia");

        Team winner1 = PlayMatch(teamA, teamB);

        Console.WriteLine("\n🏆 FINAL MATCH 🏆");
        Console.ReadLine();

        Team champion = PlayMatch(winner1, teamC);

        Console.WriteLine($"\n🎉 TOURNAMENT WINNER: {champion.Name} 🎉");
        Console.ReadLine();
    }

    private Team PlayMatch(Team team1, Team team2)
    {
        Console.WriteLine($"\nMATCH: {team1.Name} vs {team2.Name}");
        Console.ReadLine();

        bool team1BatFirst = InningsManager.Random.Next(2) == 0;

        Team battingFirst = team1BatFirst ? team1 : team2;
        Team bowlingFirst = team1BatFirst ? team2 : team1;

        Console.WriteLine($"{battingFirst.Name} won the toss and will bat first.");
        Console.ReadLine();
        int target = 0;
        Score score1 = InningsManager.PlayInnings(battingFirst, bowlingFirst,target);
        target = score1.Runs + 1; // target for 2nd innings
        Console.WriteLine($"Target : {target}");
        Score score2 = InningsManager.PlayInnings(bowlingFirst, battingFirst,target);

        Console.WriteLine("\n🏁 MATCH RESULT 🏁");
        Console.WriteLine($"{battingFirst.Name}: {score1.Runs}/{score1.Wickets}");
        Console.WriteLine($"{bowlingFirst.Name}: {score2.Runs}/{score2.Wickets}");

        return score1.Runs > score2.Runs ? battingFirst : bowlingFirst;
    }
}
