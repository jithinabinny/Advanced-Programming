using System;

// Constructor
class Program
{
    // Method to display menu
    public void show_menu()
    {
        Console.WriteLine(".....Delicious Churros:.....");
        Console.WriteLine("1. Churros with Plain Sugar - euro 6");
        Console.WriteLine("2. Churros with Cinnamon Sugar - euro 6");
        Console.WriteLine("3. Churros with Chocolate Sauce - euro 8");
        Console.WriteLine("4. Churros with Nutella - euro 8");
    }

    // Method returns price based on users choice
    public double get_price(int choice)
    {
        if(choice == 1 || choice == 2)
            return 6;
        else if (choice == 3 || choice == 4)
            return 8;
        else
            return 0; // Invalid choice
    }

    // Method returns item name based on user choice
    public string get_name(int choice)
    {
        if (choice == 1) return "Plain Sugar";
        if (choice == 2) return "Cinnamon Sugar";
        if (choice == 3) return "Chocolate Sauce";
        if (choice == 4) return "Nutella";
        return "Unknown"; // Invalid choice
    }
} 
