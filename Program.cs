using Mission3Assignment;

internal class Program
{
    private List<FoodItem> foods;
    private static void Main(string[] args)
    {
        Console.WriteLine("Welcome to Vig Inc Inventory Manager!");
        Console.WriteLine("\nPlease enter a command or enter 'help' for a list of options");

        string input = Console.ReadLine() ?? "";

        while (!input.ToLower().Equals("exit"))
        {
            switch (input.ToLower())
            {
                case "help":
                    HandleHelp();
                    break;
                case "add":
                    AddFoodItem();
                    break;
                case "delete":
                    DeleteFoodItem();
                    break;
                case "print":
                    PrintFoods();
                    break;
                default:
                    Console.WriteLine("Invalid Command. See valid commands below:");
                    HandleHelp();
                    break;
            }

            Console.WriteLine("What would you like to do next?");
            input = Console.ReadLine() ?? "";
        }

        Console.WriteLine("Thank you for using Vig Inc Inventory Manager! Have a nice day :)");
    }

    // Helper Functions
    private static void HandleHelp()
    {
        Console.WriteLine("<COMMAND> <PARAMETERS> - short description of command");
        Console.WriteLine("help - lists possible commands");
        Console.WriteLine("add <FOOD NAME> - add a food item to the tracking system. Use desired spelling and capitalization.")
    }

    private static void AddFoodItem()
    {

    }
    
    private static void DeleteFoodItem()
    {

    }

    private static void PrintFoods()
    {

    }
}