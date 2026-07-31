class Program
{
    static void Main(string[] args)
    {
        Player[] players = new Player[3];

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Player " + (i + 1));

            Console.Write("Name: ");
            string name = Console.ReadLine();

            int age;
            Console.Write("Age: ");

            while (!int.TryParse(Console.ReadLine(), out age))
            {
                Console.Write("Enter Age Again: ");
            }

            Console.Write("Player ID: ");
            string id = Console.ReadLine();

            Console.Write("Score: ");
            int score = int.Parse(Console.ReadLine());

            Console.Write("Rank (0 Beginner, 1 Intermediate, 2 Pro): ");
            int rank = int.Parse(Console.ReadLine());

            Console.Write("First Skill: ");
            string skill1 = Console.ReadLine();

            Console.Write("Second Skill: ");
            string skill2 = Console.ReadLine();

            string[] skills = { skill1, skill2 };

            players[i] = new Player(name, age, id, score, (PlayerRank)rank, skills);

            Console.WriteLine();
        }

        int[,] rounds = new int[3, 3];

        Console.WriteLine("Enter Round Scores");

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write("Player " + (i + 1) + " Round " + (j + 1) + ": ");
                rounds[i, j] = int.Parse(Console.ReadLine());
            }
        }

        string[][] achievements = new string[3][];

        achievements[0] = new string[] { "Winner", "MVP" };
        achievements[1] = new string[] { "Best Shooter" };
        achievements[2] = new string[] { "Champion", "Top Scorer", "Fast Runner" };

        Console.WriteLine("\nPlayer Information");

        foreach (Player p in players)
        {
            p.DisplayInfo();
            Console.WriteLine();
        }

        Console.WriteLine("Round Scores");

        for (int i = 0; i < 3; i++)
        {
            Console.Write("Player " + (i + 1) + ": ");

            for (int j = 0; j < 3; j++)
            {
                Console.Write(rounds[i, j] + " ");
            }

            Console.WriteLine();
        }

        Console.WriteLine("Achievements");

        for (int i = 0; i < 3; i++)
        {
            Console.Write("Player " + (i + 1) + ": ");

            foreach (string a in achievements[i])
            {
                Console.Write(a + " ");
            }

            Console.WriteLine();
        }

        int highest = players[0].CalculateFinalScore();
        int index = 0;

        for (int i = 1; i < 3; i++)
        {
            if (players[i].CalculateFinalScore() > highest)
            {
                highest = players[i].CalculateFinalScore();
                index = i;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Highest Final Score Player");
        Console.WriteLine(players[index].Name);
        Console.WriteLine(highest);

        Console.ReadKey();
    }
}