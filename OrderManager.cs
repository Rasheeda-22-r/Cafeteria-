using CafeteriaApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CafeteriaApp.Services
{
    public class OrderManager
    {
        private Dictionary<int, MenuItem> menu = new Dictionary<int, MenuItem>();
        private List<Order> orders = new List<Order>();
        private int nextOrderId = 1;

        public OrderManager()
        {
            menu.Add(1, new MenuItem(1, "Coffee", 2.5));
            menu.Add(2, new MenuItem(2, "Sandwich", 4.0));
            menu.Add(3, new MenuItem(3, "Pasta", 6.0));
            menu.Add(4, new MenuItem(4, "Juice", 3.0));
            menu.Add(5, new MenuItem(5, "Salad", 3.5));
        }

        // Fetch Menu
        public List<MenuItem> ShowMenu()
        {
            return menu.Values.ToList();
        }

        // Place Order
        public bool PlaceOrder(int itemId, string employeeName)
        {
            if (!menu.ContainsKey(itemId))
                return false;
          

            Order order = orders.FirstOrDefault(o => o.EmployeeName.Equals(employeeName, StringComparison.OrdinalIgnoreCase));

            if (order == null)
            {
                order = new Order(nextOrderId++, employeeName);
                orders.Add(order);
            }

            order.Items.Add(menu[itemId]);
            order.CalculateTotal();

            return true;
        }

        // Search Order
        public Order SearchOrder(int id)
        {
            return orders.FirstOrDefault(o => o.OrderId == id);
        }

        // Cancel Order
        public bool CancelOrder(int id)
        {
            Order order = SearchOrder(id);

            if (order != null)
            {
                orders.Remove(order);
                return true;
            }

            return false;
        }

        // Fetch All Orders
        public List<Order> GetOrders()
        {
            return orders;
        }
    }
}