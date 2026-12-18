using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using ChudoObuv.Models;

namespace ChudoObuv
{
    public partial class ProductDetailsWindow : Window
    {
        private readonly Shoe _shoe;

        public ProductDetailsWindow(Shoe shoe)
        {
            InitializeComponent();
            _shoe = shoe;
            LoadShoeDetails();
        }

        private void LoadShoeDetails()
        {
            ProductImage.Source = new BitmapImage(new Uri(_shoe.DisplayImage, UriKind.RelativeOrAbsolute));
            NameTextBlock.Text = _shoe.ShoeName;
            ManufacturerRun.Text = _shoe.ManufacturerName;
            CategoryRun.Text = _shoe.CategoryName;
            PriceRun.Text = _shoe.DisplayPrice;
            CompositionRun.Text = _shoe.Composition;
            DescriptionRun.Text = _shoe.Description;

            AllSizesRun.Text = string.Join(", ", _shoe.Sizes.Select(s => s.SizeValue));

            var availableSizes = _shoe.Sizes
                .Where(s => s.AvailableQuantity > 0)
                .OrderBy(s => s.SizeValue)
                .ToList();

            AvailableSizesComboBox.ItemsSource = availableSizes;
            AvailableSizesComboBox.DisplayMemberPath = "SizeValue";

            if (availableSizes.Count > 0)
            {
                AvailableSizesComboBox.SelectedIndex = 0;
            }
            else
            {
                QuantityLabelTextBlock.Text = "Нет доступных размеров для заказа";
                QuantityTextBox.IsEnabled = false;
                AddToOrderButton.IsEnabled = false;
            }
        }

        private void AvailableSizesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AvailableSizesComboBox.SelectedItem is ProductSizeItem selectedSize)
            {
                int alreadyInCart = AppSession.CurrentCart
                    .Where(c => c.ProductItemId == selectedSize.ProductItemId)
                    .Sum(c => c.Quantity);

                int remaining = selectedSize.AvailableQuantity - alreadyInCart;
                QuantityLabelTextBlock.Text = $"Количество пар (доступно: {remaining}):";
            }
        }

        private void QuantityTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void AddToOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableSizesComboBox.SelectedItem is not ProductSizeItem selectedSize)
            {
                MessageBox.Show("Выберите размер обуви из списка доступных.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество пар (целое число больше нуля).", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                QuantityTextBox.Focus();
                return;
            }

            int alreadyInCart = AppSession.CurrentCart
                .Where(c => c.ProductItemId == selectedSize.ProductItemId)
                .Sum(c => c.Quantity);

            int maxCanAdd = selectedSize.AvailableQuantity - alreadyInCart;

            if (quantity > maxCanAdd)
            {
                MessageBox.Show(
                    $"Невозможно добавить {quantity} пар. Доступный остаток для размера {selectedSize.SizeValue} с учётом уже добавленных в заказ позиций: {maxCanAdd} шт.\nУменьшите количество и повторите попытку.",
                    "Недостаточно товара на складе",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var existingItem = AppSession.CurrentCart
                .FirstOrDefault(c => c.ProductItemId == selectedSize.ProductItemId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                AppSession.CurrentCart.Add(new OrderItem
                {
                    ProductItemId = selectedSize.ProductItemId,
                    ShoeId = _shoe.ShoeId,
                    ShoeName = _shoe.ShoeName,
                    ManufacturerName = _shoe.ManufacturerName,
                    SizeValue = selectedSize.SizeValue,
                    Quantity = quantity,
                    UnitPrice = _shoe.FinalPrice
                });
            }

            MessageBox.Show(
                $"Товар «{_shoe.ShoeName}» (размер {selectedSize.SizeValue}, {quantity} шт.) добавлен в текущий заказ.",
                "Информация",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            AvailableSizesComboBox_SelectionChanged(null!, null!);
        }

        private void OpenCartButton_Click(object sender, RoutedEventArgs e)
        {
            OrderCartWindow cartWindow = new OrderCartWindow();
            cartWindow.ShowDialog();
            AvailableSizesComboBox_SelectionChanged(null!, null!);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
