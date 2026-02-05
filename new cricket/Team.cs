using System.Collections.Generic;

class Team
{
    public string Name;
    public List<Player> Players = new List<Player>();

    public Team(string name)
    {
        Name = name;

        if (name == "USA")
        {
            Players.Add(new Player("John Smith", PlayerRole.Batsman));
            Players.Add(new Player("Mike Johnson", PlayerRole.Batsman));
            Players.Add(new Player("Alex Brown", PlayerRole.AllRounder));
            Players.Add(new Player("Chris Lee", PlayerRole.AllRounder));
            Players.Add(new Player("Tom Harris", PlayerRole.Bowler));
            Players.Add(new Player("David Clark", PlayerRole.Bowler));
            Players.Add(new Player("Ryan Scott", PlayerRole.Bowler));
        }
        else if (name == "INDIA")
        {
            Players.Add(new Player("Virat Kohli", PlayerRole.Batsman));
            Players.Add(new Player("Rohit Sharma", PlayerRole.Batsman));
            Players.Add(new Player("Hardik Pandya", PlayerRole.AllRounder));
            Players.Add(new Player("Ravindra Jadeja", PlayerRole.AllRounder));
            Players.Add(new Player("Jasprit Bumrah", PlayerRole.Bowler));
            Players.Add(new Player("Mohammed Shami", PlayerRole.Bowler));
            Players.Add(new Player("Yuzvendra Chahal", PlayerRole.Bowler));
        }
        else if (name == "Australia")
        {
            Players.Add(new Player("David Warner", PlayerRole.Batsman));
            Players.Add(new Player("Steve Smith", PlayerRole.Batsman));
            Players.Add(new Player("Glenn Maxwell", PlayerRole.AllRounder));
            Players.Add(new Player("Pat Cummins", PlayerRole.AllRounder));
            Players.Add(new Player("Mitchell Starc", PlayerRole.Bowler));
            Players.Add(new Player("Josh Hazlewood", PlayerRole.Bowler));
            Players.Add(new Player("Adam Zampa", PlayerRole.Bowler));
        }
    }

    // Reset stats before a match
    public void ResetPlayerStats()
    {
        foreach (var player in Players)
        {
            player.ResetStats();
        }
    }
}
