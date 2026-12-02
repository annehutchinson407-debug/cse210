
// Added a few prompts to the reflection and listing activity. and an extra activity called "Goal Activity"

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Mindfulness Project.");
        bool running = true;

        while (running)
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Start goal activity");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();
            Activity activity = choice switch
            {
                "1" => new BreathingActivity(),
                "2" => new ReflectionActivity(),
                "3" => new ListingActivity(),
                "4" => new GoalActivity(),
                "5" => null,
                _ => null
            };

            if (choice == "5")
            {
                running = false;
            }
            else if (activity != null)
            {
                activity.Run();
            }
            else
            {
                Console.WriteLine("Please select a valid menu option.");
                Thread.Sleep(1500);
            }
        }

        Console.WriteLine("Thank you for taking your time for mindfulness.");
    }
}
