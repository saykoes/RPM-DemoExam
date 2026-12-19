using Lab2027DESaikou.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Lab2027DESaikou
{
    /// <summary>
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
        public ProductStock? SelectedProductStock { get; private set; }
        public ProductWindow(Product product, Lab8ShopSaikouContext context, ObservableCollection<OrderProduct>? currentOrder)
        {
            InitializeComponent();
            DataContext = product;

            var existingIds = (currentOrder ?? Enumerable.Empty<OrderProduct>())
                .Select(co => co.FkProductStockId)
                .ToHashSet();

            var availableStocks = product.ProductStocks
                .Where(ps => !existingIds.Contains(ps.PkId))
                .ToList();



            sizesBox.Text = string.Join(" ", availableStocks.Select(ps => ps.FkSize.Size1));
            orderSizesBox.ItemsSource = availableStocks;

            if (availableStocks.Any())
            {
                orderSizesBox.SelectedIndex = 0;
            } 
            else
            {
                //MessageBox.Show("Все доступные размеры этого товара уже добавлены в заказ.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                sizesBox.Text = "Все доступные размеры этого товара уже добавлены в заказ.";
                submitButton.IsEnabled = false;
                orderComboDock.Visibility = Visibility.Collapsed;
                orderQuantityDock.Visibility = Visibility.Collapsed;
            }
        }

        private void cancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void submitButton_Click(object sender, RoutedEventArgs e)
        {
            if (orderSizesBox.SelectedItem is not ProductStock selectedStock)
            {
                MessageBox.Show("Выберите размер", "Ошибка заказа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            if (!int.TryParse(quantityBox.Text, out var quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка заказа",MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int availableQuantity = selectedStock.Quantity ?? 0;

            if (quantity > availableQuantity)
            {
                MessageBox.Show("Недостаточное количество товара на складе", "Ошибка заказа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            selectedStock.CurrentQuantity = quantity;
            SelectedProductStock = selectedStock;
            DialogResult = true;
        }
    }
}
