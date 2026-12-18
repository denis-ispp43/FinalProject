using System;
using System.Collections.Generic;
using System.Linq;

namespace ChudoObuv.Models
{
    public class OrderItem
    {
        public int ProductItemId { get; set; }
        public int ShoeId { get; set; }
        public string ShoeName { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public decimal SizeValue { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public string ModelDisplay => $"{ManufacturerName} | {ShoeName}";
        public decimal TotalItemPrice => Quantity * UnitPrice;
    }

    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserId { get; set; }
        public string ClientFullName { get; set; } = string.Empty;
        public List<OrderItem> Items { get; set; } = new();

        public decimal TotalOrderPrice => Items.Sum(i => i.TotalItemPrice);
    }
}
