using Mission3Assignment;

internal class Program
{
    public List<FoodItem> foods;
    private static void Main(string[] args)
    {
        Console.WriteLine("Welcome to Vig Inc Inventory Manager!");
        Console.WriteLine("\nPlease enter a command or enter 'help' for a list of options.");

        string input = Console.ReadLine() ?? "";

        while (!input.ToLower().Equals("exit"))
        {
            switch (input.ToLower())
            {
                case "help":
                    HandleHelp();
                    break;
                case "add":
                    AddFoodItem(ref input);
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
    // Prints a list of possible commands the user can give
    private static void HandleHelp()
    {
        Console.WriteLine("<COMMAND> <PARAMETERS> - short description of command");
        Console.WriteLine("help - lists possible commands.");
        Console.WriteLine("add <FOOD NAME> - add a food item to the tracking system. Use desired spelling and capitalization.");
        Console.WriteLine("delete <FOOD NAME> - delete a food item from the tracking system.");
        Console.WriteLine("print - print the list of foods in the tracking system.\n");
        return;
    }

    // Collects all the needed information for adding a food item from the user, and then adds the food to the list
    private static void AddFoodItem(ref string input)
    {
        if (input.Split(' ').Length != 2)
        {
            Console.WriteLine("Please enter 'add', followed by a space and the name of the food you'd like to add:");
            return;
        }
        else
        {
            string foodName = input.Split(' ')[1];
            
            Console.WriteLine("Please enter the category of this food item:");
            string foodCat = Console.ReadLine() ?? "";
            while (foodCat == "")
            {
                Console.WriteLine("Food category is a required field. Please enter the category of this food item:");
                foodCat = Console.ReadLine() ?? "";
            }

            Console.WriteLine("Please enter the quantity of this food item. Values must be entered as an integer (e.g. 3, 7, 15, 300, etc.):");
            int quantity;
            string quantityInput = Console.ReadLine() ?? "";
            while (!int.TryParse(quantityInput, out quantity) && quantity > 0)
            {
                Console.WriteLine("Please enter a whole number greater than 0.");
                quantityInput = Console.ReadLine() ?? "";
            }

            Console.WriteLine("Please enter the expiration date of this food in the format MM/DD/YYYY:");
            string expDate = Console.ReadLine() ?? "";
            string[] dateComponents = expDate.Split('/');
            while (dateComponents.Length == 3)
            {
                
            }
        }
    }
    
    private static void DeleteFoodItem()
    {

    }

    private static void PrintFoods()
    {

    }
}