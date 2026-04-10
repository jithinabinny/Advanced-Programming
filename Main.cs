using System;
using System.Collections.Generic;

class Churros
{
    static void Main()
    {
        // Queue the store orders (FIFO)
        Queue<Order> orders = new Queue<Order>();
        
        // Create object of Program class 
        Program prog = new Program();
        int orderNumber = 1;
        int option;

        // Loop runs until user exists
        do
        {
            // Display menu options
            Console.WriteLine("Choose Options");
            Console.WriteLine("Place Order");
            Console.WriteLine("Deliver Order");
            Console.WriteLine("Exit");

            // Take user input
            option = Convert.ToInt32(Console.ReadLine());

            // Place order
            if (option == 1)
            {
                prog.show_menu();

                Console.Write("Choose Item :");
                int choice = Convert.ToInt32(Console.ReadLine());

                Console.Write("Choose Quantity :");
                int qty = Convert.ToInt32(Console.ReadLine());

                // Get item name and price
                string name = prog.get_name(choice);
                double price = prog.get_price(choice);

                // Create new order object
                Order order = new Order(orderNumber, name, qty);
                order.place_order(); // Display order info

                // Calculate total bill
                double total = order.pay_bill(price);
                Console.WriteLine("Total Bill : euro" + total);

                // Add order to queue
                orders.Enqueue(order);
                orderNumber++;

            }

            // Deliver order
            else if (option == 2)
            {
                if(orders.Count > 0)
                {
                    // Remove first order from queue
                    Order o =orders.Dequeue();
                    o.collect_order();
                }

                else
                {
                    Console.WriteLine("No Orders Waiting.............");
                }
            }

        }
        // Exit when user enters 0
        while (option != 0);
    }
}