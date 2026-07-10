using System;
using System.Collections.Generic;
using System.Linq;

namespace CafeteriaApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string EmployeeName { get; set; }
        public List<MenuItem> Items { get; set; }
        public double Total { get; set; }
        public DateTime Date { get; set; }

        public Order(int orderId, string employeeName)
        {
            OrderId = orderId;
            EmployeeName = employeeName;
            Items = new List<MenuItem>();
            Date = DateTime.Now;
        }

        public void CalculateTotal()
        {
            Total = Items.Sum(x => x.Price);
        }

        public override string ToString()
        {
            string itemNames = string.Join(", ", Items.Select(i => i.Name));
            return $"Order Id : {OrderId}\nEmployee : {EmployeeName}\nItems : {itemNames}\nTotal : ${Total:F2}\n";
        }
    }
}
