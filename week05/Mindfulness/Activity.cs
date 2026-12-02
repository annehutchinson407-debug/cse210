using System.Diagnostics;

abstract class Activity
{
    private readonly string _name;
    private readonly string _description;
    private int _duration;

    protected int Duration => _duration;

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void Run()
    {
        DisplayStartingMessage();
        RunActivity();
        DisplayEndingMessage();
    }

    protected abstract void RunActivity();

    protected void ShowSpinner(int seconds)
    {
        string[] spinner = { "|", "/", "-", "\\" };
        Stopwatch timer = Stopwatch.StartNew();
        int frame = 0;

        while (timer.Elapsed < TimeSpan.FromSeconds(seconds))
        {
            Console.Write(spinner[frame % spinner.Length]);
            Thread.Sleep(250);
            Console.Write("\b");
            frame++;
        }

        Console.Write(" ");
        Console.WriteLine();
    }

    protected void ShowCountdown(int seconds)
    {
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            Console.Write($"{remaining} ");
            Thread.Sleep(1000);
        }

        Console.WriteLine();
    }

    private void DisplayStartingMessage()
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        while (true)
        {
            Console.Write("How long, in seconds, would you like for your atcivity? ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out _duration) && _duration > 0)
            {
                break;
            }

            Console.WriteLine("Please enter a whole number greater than zero.");
        }

        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    private void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Good job!");
        ShowSpinner(2);
        Console.WriteLine($"You have completed {_duration} seconds of the {_name}.");
        ShowSpinner(3);
    }
}
