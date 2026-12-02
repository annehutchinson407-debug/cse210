using System.Diagnostics;

class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    protected override void RunActivity()
    {
        Stopwatch timer = Stopwatch.StartNew();
        bool breatheIn = true;

        while (timer.Elapsed < TimeSpan.FromSeconds(Duration))
        {
            Console.WriteLine(breatheIn ? "Breathe in..." : "Breathe out...");
            int pause = Math.Min(4, Math.Max(1, (int)Math.Ceiling(Duration - timer.Elapsed.TotalSeconds)));
            ShowCountdown(pause);
            breatheIn = !breatheIn;
        }
    }
}
