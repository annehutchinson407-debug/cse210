using System.Diagnostics;

class ListingActivity : Activity
{
    private static readonly string[] Prompts =
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Spirit this month?",
        "Who are some of your personal heroes?",
        "How are you working on becoming a better person?"
    };

    private readonly Random _random = new Random();

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain time.")
    {
    }

    protected override void RunActivity()
    {
        Console.WriteLine("List as many respones as you can to the following prompt:");
        Console.WriteLine($"--- {Prompts[_random.Next(Prompts.Length)]} ---");
        Console.WriteLine();
        Console.WriteLine("You may begin in:");
        ShowCountdown(5);

        Console.WriteLine("Enter one thing at a time. Press Enter after each entry:");
        Stopwatch timer = Stopwatch.StartNew();
        int itemCount = 0;
        string currentItem = "";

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
                if (!string.IsNullOrWhiteSpace(currentItem))
                {
                    itemCount++;
                }

                currentItem = "";
                Console.WriteLine();
            }
            else if (key.Key == ConsoleKey.Backspace && currentItem.Length > 0)
            {
                currentItem = currentItem.Substring(0, currentItem.Length - 1);
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                currentItem += key.KeyChar;
                Console.Write(key.KeyChar);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {itemCount} things. These are all things to be proud of!");
    }
}
