using Mission3Assignment;
using System.Globalization;
using System.Text.RegularExpressions;

internal class Program
{
    public static Dictionary<string, FoodItem> inventory = new();

    private static void Main(string[] args)
    {
        Console.WriteLine("Welcome to Vig Inc Inventory Manager!\n");
        Console.Write("\nPlease enter a command or enter 'help' for a list of options: ");

        string input = Console.ReadLine() ?? "";

        while (!input.ToLower().Equals("exit"))
        {
            switch (input.ToLower())
            {
                case "help":
                    HandleHelp();
                    break;
                case string s when Regex.IsMatch(s, @"add.*"):
                    AddFoodItem(ref input);
                    break;
                case string s when Regex.IsMatch(s, @"delete.*"):
                    DeleteFoodItem(ref input);
                    break;
                case "print":
                    PrintFoods();
                    break;
                default:
                    Console.WriteLine("Invalid Command. See valid commands below:");
                    HandleHelp();
                    break;
            }

            Console.Write("Please enter your next command: ");
            input = Console.ReadLine() ?? "";
        }

        Console.WriteLine("\nThank you for using Vig Inc Inventory Manager! Have a nice day :)");
    }

    // Helper Functions
    // Prints a list of possible commands the user can give
    private static void HandleHelp()
    {
        Console.WriteLine("\n<COMMAND> <PARAMETERS> - short description of command\n");
        Console.WriteLine("help - lists possible commands.");
        Console.WriteLine("add <FOOD NAME> - add a food item to the tracking system. Use desired spelling and capitalization.");
        Console.WriteLine("delete <FOOD NAME> - delete a food item from the tracking system.");
        Console.WriteLine("print - print the list of foods in the tracking system.");
        Console.WriteLine("exit - ends program.\n");
        return;
    }

    // Collects all the needed information for adding a food item from the user, and then adds the food to the list
    private static void AddFoodItem(ref string input)
    {
        if (input.Split(' ').Length != 2)
        {
            Console.WriteLine("If you want to add, please enter 'add', followed by a space and the name of the food you'd like to add.");
            return;
        }

        // --- Following code will only execute if the user actually input two arguments (command + food name) ---
        
        // Store food name
        string foodName = input.Split(' ')[1];
            
        // Collect and validate food category
        Console.Write("Please enter the category of this food item: ");
        string foodCat = Console.ReadLine() ?? "";
        while (foodCat == "")
        {
            Console.Write("Food category is a required field. Please enter the category of this food item: ");
            foodCat = Console.ReadLine() ?? "";
        }

        // Collect and validate food quantity
        Console.Write("Please enter the quantity of this food item. Values must be entered as an integer (e.g. 3, 7, 15, 300, etc.): ");
        int quantity;
        string quantityInput = Console.ReadLine() ?? "";
        while (!int.TryParse(quantityInput, out quantity) || quantity < 1)
        {
            Console.Write("Please enter a whole number greater than 0: ");
            quantityInput = Console.ReadLine() ?? "";
        }

        // Collect and validate food expiration date
        Console.Write("Please enter the expiration date of this food in the format 'YYYY-MM-DD': ");
        string date = Console.ReadLine() ?? "";
        DateOnly expDate;
        while (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate) || expDate < DateOnly.FromDateTime(DateTime.Today))
        {
            Console.Write("Please enter the expiration date as a future date in the format 'YYYY-MM-DD': ");
            date = Console.ReadLine() ?? "";
        }

        // Create a new FoodItem object with the info we collected
        FoodItem newFood = new(foodName, foodCat, quantity, expDate);

        // Add the new food item to the dictionary unless it is already present
        if (inventory.TryAdd(foodName, newFood))
        {
            Console.WriteLine("Food item successfully added!");
        }
        else
        {
            Console.WriteLine("This food item already exists in your inventory. If you'd like to update this item's info, try deleting the item and adding the updated version.");
        }
    }
    
    // Handles deleting a food
    private static void DeleteFoodItem(ref string input)
    {
        // Check to make sure they entered a food to delete
        if (input.Split(' ').Length != 2)
        {
            Console.WriteLine("If you want to delete, Please enter 'delete', followed by a space and the name of the food you'd like to delete.");
            return;
        }

        // --- Following code will only execute if the user actually input two arguments (command + food name) ---
        string foodName = input.Split(' ')[1];

        if (inventory.ContainsKey(foodName))
        {
            inventory.Remove(foodName);
            Console.WriteLine($"{foodName} successfully removed from your inventory!");
        }
        else
        {
            Console.WriteLine("The food you tried to remove does not exist in your inventory. Input must match inventory exactly. Double check your spelling and capitilazation.");
        }
    }

    private static void PrintFoods()
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Inventory Empty!");
            return;
        }

        Console.WriteLine("\n------------------------------------------------------------------------------------");
        foreach (var (_, foodItem) in inventory)
        {
            Console.WriteLine(foodItem);
        }
        Console.WriteLine("------------------------------------------------------------------------------------\n");
    }
}