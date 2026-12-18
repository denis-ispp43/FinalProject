using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ChudoObuv.Data;
using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv
{
    public partial class MainWindow : Window
    {
        private bool _isInitialized;
        private List<Shoe> _allShoes = new();

        public MainWindow()
        {
            InitializeComponent();

            UserFullNameTextBlock.Text = AppSession.CurrentUser != null
                ? $"{AppSession.CurrentUser.FullName} ({AppSession.CurrentUser.RoleName})"
                : "Гость";

            FilterPanel.Visibility = AppSession.IsAuthorized
                ? Visibility.Visible
                : Visibility.Collapsed;

            CartButton.Visibility = AppSession.IsAuthorized
                ? Visibility.Visible
                : Visibility.Collapsed;

            string? role = AppSession.CurrentUser?.RoleName;
            OrdersButton.Visibility = (role == "Менеджер" || role == "Администратор")
                ? Visibility.Visible
                : Visibility.Collapsed;

            LoadShoesFromDb();
            LoadCategories();
            _isInitialized = true;
            UpdateCatalog();
        }

        private void LoadShoesFromDb()
        {
            using AppDbContext db = new AppDbContext();
            var dbShoes = db.Shoes
                .Include(s => s.Category)
                .Include(s => s.Manufacturer)
                .Include(s => s.ProductItems)
                    .ThenInclude(pi => pi.Size)
                .Include(s => s.ProductItems)
                    .ThenInclude(pi => pi.OrderItems)
                        .ThenInclude(oi => oi.Order)
                .ToList();

            _allShoes = dbShoes.Select(s => new Shoe
            {
                ShoeId = s.ShoeId,
                ShoeName = s.ShoeName,
                CategoryName = s.Category.CategoryName,
                ManufacturerName = s.Manufacturer.ManufacturerName,
                Price = s.Price,
                Composition = s.Composition,
                Description = s.Description,
                ImagePath = s.ImagePath,
                Sizes = s.ProductItems.Select(pi => new ProductSizeItem
                {
                    ProductItemId = pi.ProductItemId,
                    SizeValue = pi.Size.SizeValue,
                    AvailableQuantity = pi.AvailableQuantity
                }).ToList(),
                OrderDates = s.ProductItems
                    .SelectMany(pi => pi.OrderItems)
                    .Select(oi => oi.Order.OrderDate)
                    .Distinct()
                    .ToList()
            }).ToList();
        }

        private void LoadCategories()
        {
            List<string> categories = new() { "Все категории" };
            categories.AddRange(_allShoes
                .Select(s => s.CategoryName)
                .Distinct()
                .OrderBy(c => c));

            CategoryComboBox.ItemsSource = categories;
            CategoryComboBox.SelectedIndex = 0;
        }

        private void FilterControls_Changed(object sender, EventArgs e)
        {
            if (_isInitialized)
            {
                UpdateCatalog();
            }
        }

        private void UpdateCatalog()
        {
            IEnumerable<Shoe> filtered = _allShoes;

            if (AppSession.IsAuthorized)
            {
                string searchText = SearchTextBox.Text.Trim();
                if (!string.IsNullOrEmpty(searchText))
                {
                    filtered = filtered.Where(s =>
                        s.ShoeName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        s.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase));
                }

                if (CategoryComboBox.SelectedItem is string selectedCategory &&
                    selectedCategory != "Все категории")
                {
                    filtered = filtered.Where(s => s.CategoryName == selectedCategory);
                }

                switch (SortComboBox.SelectedIndex)
                {
                    case 1:
                        filtered = filtered.OrderBy(s => s.FinalPrice);
                        break;
                    case 2:
                        filtered = filtered.OrderByDescending(s => s.FinalPrice);
                        break;
                }
            }

            ShoesListBox.ItemsSource = filtered.ToList();
        }

        private void ShoesListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!AppSession.IsAuthorized)
            {
                MessageBox.Show("Просмотр подробной информации о товаре и оформление заказа доступны только авторизованным пользователям.",
                    "Доступ ограничен", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (ShoesListBox.SelectedItem is Shoe selectedShoe)
            {
                ProductDetailsWindow detailsWindow = new ProductDetailsWindow(selectedShoe);
                detailsWindow.ShowDialog();
                LoadShoesFromDb();
                UpdateCatalog();
            }
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            OrderCartWindow cartWindow = new OrderCartWindow();
            cartWindow.ShowDialog();
            LoadShoesFromDb();
            UpdateCatalog();
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow ordersWindow = new OrdersWindow();
            ordersWindow.ShowDialog();
            LoadShoesFromDb();
            UpdateCatalog();
        }


        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppSession.CurrentUser = null;
            AppSession.CurrentCart.Clear();
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }
    }
}
