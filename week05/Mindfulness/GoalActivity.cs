using System.Diagnostics;

class GoalActivity : Activity
{
    public GoalActivity()
        : base(
            "Goal Activity",
            "This activity will help you identify and list the goals you are currently working towards.")
    {
    }

    protected override void RunActivity()
    {
        Console.WriteLine("List your current goals, one goal at a time.");
        Console.WriteLine("Press Enter after each goal:");

        Stopwatch timer = Stopwatch.StartNew();
        int goalCount = 0;
        string currentGoal = "";

        while (timer.Elapsed < TimeSpan.FromSeconds(Duration))
        {
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(50);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                if (!string.IsNullOrWhiteSpace(currentGoal))
                {
                    goalCount++;
                }

                currentGoal = "";
                Console.WriteLine();
            }
            else if (key.Key == ConsoleKey.Backspace && currentGoal.Length > 0)
            {
                currentGoal = currentGoal.Substring(0, currentGoal.Length - 1);
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                currentGoal += key.KeyChar;
                Console.Write(key.KeyChar);
            }
        }

        if (!string.IsNullOrWhiteSpace(currentGoal))
        {
            goalCount++;
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {goalCount} current goals. Keep working towards them!");
    }
}
