using System;
using System.Collections.Generic;
using System.Linq;

namespace ChudoObuv.Models
{
    public class ProductSizeItem
    {
        public int ProductItemId { get; set; }
        public decimal SizeValue { get; set; }
        public int AvailableQuantity { get; set; }
    }

    public class Shoe
    {
        public int ShoeId { get; set; }
        public string ShoeName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Composition { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImagePath { get; set; }

        public List<ProductSizeItem> Sizes { get; set; } = new();
        public List<DateTime> OrderDates { get; set; } = new();

        public string HeaderTitle => $"{ManufacturerName} | {ShoeName}";

        public string DisplayImage
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(ImagePath))
                {
                    string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Products", ImagePath);
                    if (System.IO.File.Exists(fullPath))
                    {
                        return fullPath;
                    }
                }
                return "pack://application:,,,/Resources/picture.png";
            }
        }


        public int TotalQuantity => Sizes.Sum(s => s.AvailableQuantity);

        public string QuantityText => TotalQuantity > 5 ? "много" : "мало";

        public bool IsLowStock => TotalQuantity <= 3;

        public bool HasDiscount
        {
            get
            {
                DateTime now = DateTime.Now;
                DateTime firstDayCurrentMonth = new DateTime(now.Year, now.Month, 1);
                DateTime firstDayPrevMonth = firstDayCurrentMonth.AddMonths(-1);
                DateTime lastDayPrevMonth = firstDayCurrentMonth.AddDays(-1);

                bool orderedInPrevMonth = OrderDates.Any(d => d.Date >= firstDayPrevMonth && d.Date <= lastDayPrevMonth);
                return !orderedInPrevMonth;
            }
        }

        public decimal FinalPrice => HasDiscount ? Math.Round(Price * 0.75m, 2) : Price;

        public string DisplayPrice => HasDiscount
            ? $"{FinalPrice:N2} ₽ (скидка 25%)"
            : $"{FinalPrice:N2} ₽";
    }
}
