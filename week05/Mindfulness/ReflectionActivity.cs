using System.Diagnostics;

class ReflectionActivity : Activity
{
    private static readonly string[] Prompts =
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless.",
        "Think of a time when you noticed the Holy Spirit in your life.",
        "Think of a time you spent with people you like."
    };

    private static readonly string[] Questions =
    {
        "Why was this experience meaningfull to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    };

    private readonly Random _random = new Random();

    public ReflectionActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize how the Lord has blessed you in this life.")
    {
    }

    protected override void RunActivity()
    {
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine($"--- {Prompts[_random.Next(Prompts.Length)]} ---");
        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press Enter to continue.");
        Console.ReadLine();

        Stopwatch timer = Stopwatch.StartNew();
        while (timer.Elapsed < TimeSpan.FromSeconds(Duration))
        {
            Console.Write($"> {Questions[_random.Next(Questions.Length)]} ");
            int pause = Math.Min(5, Math.Max(1, (int)Math.Ceiling(Duration - timer.Elapsed.TotalSeconds)));
            ShowSpinner(pause);
        }
    }
}
