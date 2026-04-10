using System;

class Order
{
    // Attributes- store order data
    public int order_no;
    public string order_details;
    public int quantity;
    public double bill;

    // Constructor
    // Automatically called when an object is created
    public Order(int no, string details, int qty)
    {
        order_no = no;
        order_details = details;
        quantity = qty;
    }

    // Method place order
    public void place_order()
    {
        Console.WriteLine("Order Placed Successfully");
        Console.WriteLine("Order Number : " + order_no);
    }

    // Method calculate and return bill
    public double pay_bill(double price)
    {
        bill = price * quantity;
        return bill;
    }

    //method collect order and delivery confirmation
    public void collect_order()
    {
        Console.WriteLine("Order " + order_no + "is Delevered....");
    }
}



