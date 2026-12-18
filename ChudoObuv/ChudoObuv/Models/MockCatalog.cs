using System;
using System.Collections.Generic;

namespace ChudoObuv.Models
{
    public static class MockCatalog
    {
        public static List<Shoe> Shoes { get; } = new()
        {
            new Shoe
            {
                ShoeId = 1,
                ManufacturerName = "Малыш-Спорт",
                ShoeName = "Кроссовки детские «Звёздочка» экокожа",
                CategoryName = "Детская обувь",
                Price = 2190,
                Composition = "Экокожа, текстиль, резина",
                Description = "Удобные повседневные кроссовки для детей с дышащей стелькой.",
                ImagePath = null,
                Sizes = new List<ProductSizeItem>
                {
                    new() { ProductItemId = 1, SizeValue = 20, AvailableQuantity = 20 },
                    new() { ProductItemId = 2, SizeValue = 21, AvailableQuantity = 20 }
                },
                OrderDates = new List<DateTime> { new(2026, 4, 2) }
            },
            new Shoe
            {
                ShoeId = 2,
                ManufacturerName = "Кожевенные традиции",
                ShoeName = "Туфли женские натуральная кожа с металлическими вставками",
                CategoryName = "Женская обувь",
                Price = 7757,
                Composition = "Натуральная кожа 100%",
                Description = "Элегантные женские туфли для офиса и торжественных мероприятий.",
                ImagePath = null,
                Sizes = new List<ProductSizeItem>
                {
                    new() { ProductItemId = 3, SizeValue = 36, AvailableQuantity = 2 },
                    new() { ProductItemId = 4, SizeValue = 38, AvailableQuantity = 2 } 
                },
                OrderDates = new List<DateTime> { new(2026, 4, 12) }
            },
            new Shoe
            {
                ShoeId = 3,
                ManufacturerName = "Барбари",
                ShoeName = "Ботинки мужские демисезонные",
                CategoryName = "Мужская обувь",
                Price = 21500,
                Composition = "Натуральная кожа, байка",
                Description = "Классические демисезонные ботинки для прохладной погоды.",
                ImagePath = null,
                Sizes = new List<ProductSizeItem>
                {
                    new() { ProductItemId = 5, SizeValue = 41, AvailableQuantity = 1 },
                    new() { ProductItemId = 6, SizeValue = 42, AvailableQuantity = 1 } 
                },
                OrderDates = new List<DateTime> { DateTime.Now.AddMonths(-1) }
            }
        };
    }
}
