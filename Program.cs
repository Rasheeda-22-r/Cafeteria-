using CafeteriaApp.Models;
using CafeteriaApp.Services;
using System;

namespace CafeteriaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OrderManager manager = new OrderManager();
            int choice;

            do
            {
                Console.WriteLine("\n===== CAFETERIA MANAGEMENT =====");
                Console.WriteLine("1. Show Menu");
                Console.WriteLine("2. Place Order");
                Console.WriteLine("3. View All Orders");
                Console.WriteLine("4. Search Order");
                Console.WriteLine("5. Cancel Order");
                Console.WriteLine("0. Exit");
                Console.Write("Enter Choice : ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\nMenu Items");
                        foreach (var item in manager.ShowMenu())
                            Console.WriteLine(item);
                        break;

                    case 2:
                        Console.Write("Employee Name : ");
                        string name = Console.ReadLine();

                        while (true)
                        {
                            Console.WriteLine("\nMenu");
                            foreach (var item in manager.ShowMenu())
                                Console.WriteLine(item);

                            Console.Write("Enter Item Id (0 to Finish) : ");
                            int id = Convert.ToInt32(Console.ReadLine());

                            if (id == 0)
                                break;

                            if (manager.PlaceOrder(id, name))
                                Console.WriteLine("Item Added.");
                            else
                                Console.WriteLine("Invalid Item.");
                        }

                        break;

                    case 3:
                        var orders = manager.GetOrders();

                        if (orders.Count == 0)
                        {
                            Console.WriteLine("No Orders.");
                        }
                        else
                        {
                            foreach (var order in orders)
                                Console.WriteLine(order);
                        }
                        break;

                    case 4:
                        Console.Write("Enter Order Id : ");
                        int searchId = Convert.ToInt32(Console.ReadLine());

                        var result = manager.SearchOrder(searchId);

                        if (result != null)
                            Console.WriteLine(result);
                        else
                            Console.WriteLine("Order Not Found.");
                        break;

                    case 5:
                        Console.Write("Enter Order Id : ");
                        int cancelId = Convert.ToInt32(Console.ReadLine());

                        if (manager.CancelOrder(cancelId))
                            Console.WriteLine("Order Cancelled.");
                        else
                            Console.WriteLine("Order Not Found.");
                        break;

                    case 0:
                        Console.WriteLine("Thank You.");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice.");
                        break;
                }

            } while (choice != 0);
        }
    }
}
