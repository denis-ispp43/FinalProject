using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using ClosedXML.Excel;

namespace ChudoObuv.Data
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            using AppDbContext db = new AppDbContext();
            db.Database.EnsureCreated();

            if (db.Users.Any())
            {
                return;
            }

            string importFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportData");
            if (!Directory.Exists(importFolder))
            {
                MessageBox.Show($"Папка импорта не найдена по пути:\n{importFolder}",
                    "Ошибка импорта БД", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                ImportUsers(db, FindExcelFile(importFolder, "users"));
                ImportSizes(db, FindExcelFile(importFolder, "sizes"));
                ImportShoes(db, FindExcelFile(importFolder, "shoes"));
                ImportStock(db, FindExcelFile(importFolder, "stock"));
                ImportOrders(db, FindExcelFile(importFolder, "orders"));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при заполнении базы данных из Excel:\n{ex.Message}",
                    "Ошибка импорта БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string FindExcelFile(string folder, string baseName)
        {
            string xlsx = Path.Combine(folder, baseName + ".xlsx");
            if (File.Exists(xlsx)) return xlsx;

            string csv = Path.Combine(folder, baseName + ".csv");
            if (File.Exists(csv)) return csv;

            throw new FileNotFoundException($"Не найден файл {baseName}.xlsx (или {baseName}.csv) в папке {folder}");
        }

        private static List<string[]> ReadExcel(string filePath, int minColumns)
        {
            List<string[]> rows = new();
            using XLWorkbook workbook = new XLWorkbook(filePath);
            IXLWorksheet worksheet = workbook.Worksheets.First();

            var usedRows = worksheet.RowsUsed().Skip(1); 
            foreach (var row in usedRows)
            {
                string[] cells = new string[minColumns];
                for (int i = 0; i < minColumns; i++)
                {
                    cells[i] = row.Cell(i + 1).GetFormattedString().Trim();
                }

                if (cells.Any(c => !string.IsNullOrWhiteSpace(c)))
                {
                    rows.Add(cells);
                }
            }

            return rows;
        }

        private static void ImportUsers(AppDbContext db, string path)
        {
            foreach (string[] row in ReadExcel(path, 5))
            {
                string lastName = row[0];
                string firstName = row[1];
                string? middleName = string.IsNullOrWhiteSpace(row[2]) ? null : row[2];
                string login = row[3];
                string roleName = row[4];

                DbRole? role = db.Roles.FirstOrDefault(r => r.RoleName == roleName);
                if (role == null)
                {
                    role = new DbRole { RoleName = roleName };
                    db.Roles.Add(role);
                    db.SaveChanges();
                }

                db.Users.Add(new DbUser
                {
                    LastName = lastName,
                    FirstName = firstName,
                    MiddleName = middleName,
                    Login = login,
                    RoleId = role.RoleId
                });
            }
            db.SaveChanges();
        }

        private static void ImportSizes(AppDbContext db, string path)
        {
            foreach (string[] row in ReadExcel(path, 1))
            {
                string raw = row[0].Replace(',', '.');
                if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal sizeVal))
                {
                    if (!db.Sizes.Any(s => s.SizeValue == sizeVal))
                    {
                        db.Sizes.Add(new DbSize { SizeValue = sizeVal });
                    }
                }
            }
            db.SaveChanges();
        }

        private static void ImportShoes(AppDbContext db, string path)
        {
            foreach (string[] row in ReadExcel(path, 8))
            {
                string catName = row[0];
                string subcatName = row[1];
                string imageName = row[2];
                string shoeName = row[3].Replace('\u00A0', ' ');
                string manufName = row[4];
                string description = row[5];
                string composition = row[6];
                decimal price = decimal.Parse(row[7].Replace(',', '.').Replace(" ", ""), NumberStyles.Any, CultureInfo.InvariantCulture);

                DbCategory? category = db.Categories.FirstOrDefault(c => c.CategoryName == catName);
                if (category == null)
                {
                    category = new DbCategory { CategoryName = catName };
                    db.Categories.Add(category);
                    db.SaveChanges();
                }

                DbSubcategory? subcategory = db.Subcategories.FirstOrDefault(s => s.SubcategoryName == subcatName);
                if (subcategory == null)
                {
                    subcategory = new DbSubcategory { SubcategoryName = subcatName };
                    db.Subcategories.Add(subcategory);
                    db.SaveChanges();
                }

                DbManufacturer? manufacturer = db.Manufacturers.FirstOrDefault(m => m.ManufacturerName == manufName);
                if (manufacturer == null)
                {
                    manufacturer = new DbManufacturer { ManufacturerName = manufName };
                    db.Manufacturers.Add(manufacturer);
                    db.SaveChanges();
                }

                db.Shoes.Add(new DbShoe
                {
                    ShoeName = shoeName,
                    CategoryId = category.CategoryId,
                    SubcategoryId = subcategory.SubcategoryId,
                    ManufacturerId = manufacturer.ManufacturerId,
                    Price = price,
                    Composition = composition,
                    Description = description,
                    ImagePath = string.IsNullOrWhiteSpace(imageName) ? null : imageName
                });
            }
            db.SaveChanges();
        }

        private static DbShoe? FindShoe(AppDbContext db, string shoeName, string manufName)
        {
            string cleanName = shoeName.Trim().Replace('\u00A0', ' ');
            string cleanManuf = manufName.Trim();

            return db.Shoes.FirstOrDefault(s =>
                s.Manufacturer.ManufacturerName == cleanManuf &&
                (s.ShoeName == cleanName || s.ShoeName.StartsWith(cleanName)));
        }

        private static void ImportStock(AppDbContext db, string path)
        {
            foreach (string[] row in ReadExcel(path, 4))
            {
                string shoeName = row[0];
                string manufName = row[1];
                decimal sizeVal = decimal.Parse(row[2].Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture);
                int qty = int.Parse(row[3]);

                DbShoe? shoe = FindShoe(db, shoeName, manufName);
                DbSize? size = db.Sizes.FirstOrDefault(s => s.SizeValue == sizeVal);

                if (shoe != null && size != null)
                {
                    db.ProductItems.Add(new DbProductItem
                    {
                        ShoeId = shoe.ShoeId,
                        SizeId = size.SizeId,
                        AvailableQuantity = qty
                    });
                }
            }
            db.SaveChanges();
        }

        private static void ImportOrders(AppDbContext db, string path)
        {
            Dictionary<int, DbOrder> createdOrders = new();
            var allUsers = db.Users.ToList();

            foreach (string[] row in ReadExcel(path, 9))
            {
                int csvOrderNum = int.Parse(row[0]);
                DateTime orderDate = DateTime.Parse(row[1], CultureInfo.InvariantCulture);
                string fullName = row[2];
                string shoeName = row[4];
                string manufName = row[5];
                decimal sizeVal = decimal.Parse(row[6].Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture);
                int qty = int.Parse(row[7]);
                decimal unitPrice = decimal.Parse(row[8].Replace(',', '.').Replace(" ", ""), NumberStyles.Any, CultureInfo.InvariantCulture);

                if (!createdOrders.TryGetValue(csvOrderNum, out DbOrder? order))
                {
                    DbUser? user = allUsers.FirstOrDefault(u =>
                        $"{u.LastName} {u.FirstName} {u.MiddleName}".Trim() == fullName);

                    if (user == null)
                    {
                        continue;
                    }

                    order = new DbOrder
                    {
                        OrderDate = orderDate,
                        UserId = user.UserId
                    };
                    db.Orders.Add(order);
                    db.SaveChanges();
                    createdOrders[csvOrderNum] = order;
                }

                DbShoe? shoe = FindShoe(db, shoeName, manufName);
                DbProductItem? productItem = shoe == null
                    ? null
                    : db.ProductItems.FirstOrDefault(pi => pi.ShoeId == shoe.ShoeId && pi.Size.SizeValue == sizeVal);

                if (productItem != null)
                {
                    db.OrderItems.Add(new DbOrderItem
                    {
                        OrderId = order.OrderId,
                        ProductItemId = productItem.ProductItemId,
                        Quantity = qty,
                        UnitPrice = unitPrice
                    });
                }
            }
            db.SaveChanges();
        }
    }
}
