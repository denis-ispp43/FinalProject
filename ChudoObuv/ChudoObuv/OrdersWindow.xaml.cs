using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ChudoObuv.Data;
using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv
{
    public partial class OrdersWindow : Window
    {
        private bool IsAdmin => AppSession.CurrentUser?.RoleName == "Администратор";

        public OrdersWindow()
        {
            InitializeComponent();

            RoleInfoTextBlock.Text = $"{AppSession.CurrentUser?.FullName} ({AppSession.CurrentUser?.RoleName})";

            if (IsAdmin)
            {
                AdminDatePanel.Visibility = Visibility.Visible;
                RemoveOrderItemButton.Visibility = Visibility.Visible;
            }

            LoadOrders();
        }

        private void LoadOrders()
        {
            int? selectedId = (OrdersDataGrid.SelectedItem as OrderViewModel)?.OrderId;

            using AppDbContext db = new AppDbContext();
            var orders = db.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.OrderId)
                .ToList()
                .Select(o => new OrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    CustomerFullName = $"{o.User.LastName} {o.User.FirstName} {o.User.MiddleName}".Trim(),
                    ItemsCount = o.OrderItems.Sum(oi => oi.Quantity),
                    TotalSum = o.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice)
                })
                .ToList();

            OrdersDataGrid.ItemsSource = orders;

            if (selectedId.HasValue)
            {
                OrdersDataGrid.SelectedItem = orders.FirstOrDefault(o => o.OrderId == selectedId.Value);
            }
            else if (orders.Count > 0)
            {
                OrdersDataGrid.SelectedIndex = 0;
            }
            else
            {
                OrderItemsDataGrid.ItemsSource = null;
                SelectedOrderTotalTextBlock.Text = "Итого по заказу: 0,00 ₽";
            }
        }

        private void OrdersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is not OrderViewModel selectedOrder)
            {
                OrderItemsDataGrid.ItemsSource = null;
                SelectedOrderTotalTextBlock.Text = "Итого по заказу: 0,00 ₽";
                return;
            }

            OrderDatePicker.SelectedDate = selectedOrder.OrderDate;

            using AppDbContext db = new AppDbContext();
            var items = db.OrderItems
                .Include(oi => oi.ProductItem)
                    .ThenInclude(pi => pi.Shoe)
                        .ThenInclude(s => s.Manufacturer)
                .Include(oi => oi.ProductItem)
                    .ThenInclude(pi => pi.Size)
                .Where(oi => oi.OrderId == selectedOrder.OrderId)
                .ToList()
                .Select(oi => new OrderItemViewModel
                {
                    OrderItemId = oi.OrderItemId,
                    ShoeName = oi.ProductItem.Shoe.ShoeName,
                    ManufacturerName = oi.ProductItem.Shoe.Manufacturer.ManufacturerName,
                    SizeValue = oi.ProductItem.Size.SizeValue,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                })
                .ToList();

            OrderItemsDataGrid.ItemsSource = items;
            decimal total = items.Sum(i => i.LineTotal);
            SelectedOrderTotalTextBlock.Text = $"Итого по заказу: {total:N2} ₽";
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is not OrderViewModel selectedOrder)
            {
                MessageBox.Show("Выберите заказ для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Вы действительно хотите удалить заказ №{selectedOrder.OrderId} от {selectedOrder.OrderDate:dd.MM.yyyy}?\nТовары из заказа вернутся на склад.",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            using AppDbContext db = new AppDbContext();
            var dbOrder = db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.OrderId == selectedOrder.OrderId);

            if (dbOrder != null)
            {
                foreach (var item in dbOrder.OrderItems)
                {
                    var productItem = db.ProductItems.FirstOrDefault(pi => pi.ProductItemId == item.ProductItemId);
                    if (productItem != null)
                    {
                        productItem.AvailableQuantity += item.Quantity;
                    }
                }

                db.Orders.Remove(dbOrder);
                db.SaveChanges();
            }

            LoadOrders();
        }

        private void SaveDateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin)
            {
                return;
            }

            if (OrdersDataGrid.SelectedItem is not OrderViewModel selectedOrder)
            {
                MessageBox.Show("Выберите заказ для изменения даты.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!OrderDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Укажите корректную дату заказа.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using AppDbContext db = new AppDbContext();
            var dbOrder = db.Orders.FirstOrDefault(o => o.OrderId == selectedOrder.OrderId);
            if (dbOrder != null)
            {
                dbOrder.OrderDate = OrderDatePicker.SelectedDate.Value;
                db.SaveChanges();
            }

            MessageBox.Show("Дата заказа успешно обновлена.", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
            LoadOrders();
        }

        private void RemoveOrderItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin)
            {
                return;
            }

            if (OrderItemsDataGrid.SelectedItem is not OrderItemViewModel selectedItem)
            {
                MessageBox.Show("Выберите товарную позицию в нижней таблице для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Удалить позицию «{selectedItem.ShoeName}» (размер {selectedItem.SizeValue}) из заказа?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            using AppDbContext db = new AppDbContext();
            var dbItem = db.OrderItems.FirstOrDefault(oi => oi.OrderItemId == selectedItem.OrderItemId);
            if (dbItem != null)
            {
                var productItem = db.ProductItems.FirstOrDefault(pi => pi.ProductItemId == dbItem.ProductItemId);
                if (productItem != null)
                {
                    productItem.AvailableQuantity += dbItem.Quantity;
                }

                db.OrderItems.Remove(dbItem);
                db.SaveChanges();
            }

            LoadOrders();
        }

        private void CreateOrderButton_Click(object sender, RoutedEventArgs e)
        {
            using AppDbContext db = new AppDbContext();
            NewOrderUserComboBox.ItemsSource = db.Users
                .OrderBy(u => u.LastName)
                .Select(u => new UserSelectItem
                {
                    UserId = u.UserId,
                    FullName = $"{u.LastName} {u.FirstName} {u.MiddleName}".Trim()
                })
                .ToList();

            NewOrderProductComboBox.ItemsSource = db.ProductItems
                .Include(pi => pi.Shoe)
                .Include(pi => pi.Size)
                .Where(pi => pi.AvailableQuantity > 0)
                .OrderBy(pi => pi.Shoe.ShoeName)
                .Select(pi => new ProductSelectItem
                {
                    ProductItemId = pi.ProductItemId,
                    Price = pi.Shoe.Price,
                    AvailableQuantity = pi.AvailableQuantity,
                    DisplayText = $"{pi.Shoe.ShoeName} | р.{pi.Size.SizeValue} (ост: {pi.AvailableQuantity} шт.) — {pi.Shoe.Price:N2} ₽"
                })
                .ToList();

            if (NewOrderUserComboBox.Items.Count > 0) NewOrderUserComboBox.SelectedIndex = 0;
            if (NewOrderProductComboBox.Items.Count > 0) NewOrderProductComboBox.SelectedIndex = 0;
            NewOrderQtyTextBox.Text = "1";
            NewOrderPanel.Visibility = Visibility.Visible;
        }

        private void ConfirmNewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (NewOrderUserComboBox.SelectedItem is not UserSelectItem selectedUser ||
                NewOrderProductComboBox.SelectedItem is not ProductSelectItem selectedProduct)
            {
                MessageBox.Show("Выберите покупателя и товар.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(NewOrderQtyTextBox.Text.Trim(), out int qty) || qty <= 0)
            {
                MessageBox.Show("Количество должно быть положительным целым числом.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using AppDbContext db = new AppDbContext();
            var dbProduct = db.ProductItems.FirstOrDefault(pi => pi.ProductItemId == selectedProduct.ProductItemId);
            if (dbProduct == null || dbProduct.AvailableQuantity < qty)
            {
                MessageBox.Show($"Недостаточно товара на складе. Доступно: {dbProduct?.AvailableQuantity ?? 0} шт.",
                    "Ошибка остатков", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DbOrder newOrder = new DbOrder
            {
                OrderDate = DateTime.Now,
                UserId = selectedUser.UserId
            };
            db.Orders.Add(newOrder);
            db.SaveChanges();

            dbProduct.AvailableQuantity -= qty;
            db.OrderItems.Add(new DbOrderItem
            {
                OrderId = newOrder.OrderId,
                ProductItemId = dbProduct.ProductItemId,
                Quantity = qty,
                UnitPrice = selectedProduct.Price
            });
            db.SaveChanges();

            NewOrderPanel.Visibility = Visibility.Collapsed;
            LoadOrders();
        }

        private void CancelNewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            NewOrderPanel.Visibility = Visibility.Collapsed;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private class OrderViewModel
        {
            public int OrderId { get; set; }
            public DateTime OrderDate { get; set; }
            public string CustomerFullName { get; set; } = string.Empty;
            public int ItemsCount { get; set; }
            public decimal TotalSum { get; set; }
        }

        private class OrderItemViewModel
        {
            public int OrderItemId { get; set; }
            public string ShoeName { get; set; } = string.Empty;
            public string ManufacturerName { get; set; } = string.Empty;
            public decimal SizeValue { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal => Quantity * UnitPrice;
        }

        private class UserSelectItem
        {
            public int UserId { get; set; }
            public string FullName { get; set; } = string.Empty;
        }

        private class ProductSelectItem
        {
            public int ProductItemId { get; set; }
            public decimal Price { get; set; }
            public int AvailableQuantity { get; set; }
            public string DisplayText { get; set; } = string.Empty;
        }
    }
}
