using Lab2027DESaikou.Models;
using Microsoft.EntityFrameworkCore;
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
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        private readonly ObservableCollection<OrderProduct> _currentOrder;
        private int _userId;
        private readonly bool _isEditing;
        private readonly int? _orderId;

        public event Action? OrderSubmitted;

        public OrderWindow(ObservableCollection<OrderProduct> currentOrder, int currentUserId, bool isEditing = false, int? orderId = null, DateTime? orderDate = null)
        {
            InitializeComponent();
            _currentOrder = currentOrder;
            orderGrid.ItemsSource = _currentOrder;
            _userId = currentUserId;
            _orderId = orderId;

            if (isEditing)
            {
                submitButton.Content = "Сохранить";
                _isEditing = true;
                orderDatePicker.Visibility = Visibility.Visible;
                orderDatePicker.SelectedDate = orderDate ?? DateTime.Today;
            }
        }

        private void submitButton_Click(object sender, RoutedEventArgs e)
        {
            using var db = new Lab8ShopSaikouContext();

            if (_isEditing && _orderId.HasValue)
            {
                var existingOrder = db.Orders
                    .Include(o => o.OrderProducts)
                    .FirstOrDefault(o => o.PkId == _orderId.Value);

                if (existingOrder == null) return;

                if (orderDatePicker.SelectedDate.HasValue)
                {
                    existingOrder.Date = orderDatePicker.SelectedDate.Value;
                }

                // If user removed all items from the order, delete the empty order completely
                if (_currentOrder.Count == 0)
                {
                    db.OrderProducts.RemoveRange(existingOrder.OrderProducts);
                    db.Orders.Remove(existingOrder);
                    db.SaveChanges();

                    OrderSubmitted?.Invoke();
                    MessageBox.Show("Заказ удален, так как в нем не осталось товаров", "Редактирование заказа", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                    return;
                }

                // Find OrderProducts that were removed from _currentOrder
                var remainingStockIds = _currentOrder.Select(co => co.FkProductStockId).ToHashSet();
                var itemsToRemove = existingOrder.OrderProducts
                    .Where(op => !remainingStockIds.Contains(op.FkProductStockId))
                    .ToList();

                db.OrderProducts.RemoveRange(itemsToRemove);
                db.SaveChanges();

                OrderSubmitted?.Invoke();
                MessageBox.Show("Изменения сохранены", "Редактирование заказа", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
                return;
            }

            // --- Existing logic for creating a brand-new order ---
            int nextOrderId = (db.Orders.Max(o => (int?)o.PkId) ?? 0) + 1;

            var newOrder = new Order
            {
                PkId = nextOrderId,
                Date = DateTime.Now,
                FkUserId = _userId,
                OrderProducts = _currentOrder.Select(item => new OrderProduct
                {
                    FkProductStockId = item.FkProductStockId,
                    OrderQuantity = item.OrderQuantity,
                    FinalProductPrice = item.FinalProductPrice,
                }).ToList()
            };

            foreach (var item in _currentOrder)
            {
                var stockInDb = db.ProductStocks.Find(item.FkProductStockId);
                if (stockInDb != null)
                {
                    stockInDb.Quantity = (stockInDb.Quantity ?? 0) - item.OrderQuantity;
                }
            }

            db.Orders.Add(newOrder);
            db.SaveChanges();

            OrderSubmitted?.Invoke();

            MessageBox.Show("Заказ оформлен", "Оформление заказа", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }


        private void cancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            _currentOrder?.Clear();
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = orderGrid.SelectedItems.Cast<OrderProduct>().ToList();
            if (selectedItems.Count == 0) return;

            // If editing an existing order and removing these items leaves 0 items
            if (_isEditing && _orderId.HasValue && _currentOrder.Count - selectedItems.Count == 0)
            {
                var confirm = MessageBox.Show(
                    "В заказе не останется товаров, и он будет полностью удален. Продолжить?",
                    "Удаление заказа",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirm != MessageBoxResult.Yes) return;

                using var db = new Lab8ShopSaikouContext();
                var existingOrder = db.Orders
                    .Include(o => o.OrderProducts)
                    .FirstOrDefault(o => o.PkId == _orderId.Value);

                if (existingOrder != null)
                {
                    db.OrderProducts.RemoveRange(existingOrder.OrderProducts);
                    db.Orders.Remove(existingOrder);
                    db.SaveChanges();
                }

                _currentOrder.Clear();
                OrderSubmitted?.Invoke();
                this.Close();
                return;
            }

            // Otherwise, just remove the selected items from the grid
            foreach (var item in selectedItems)
            {
                _currentOrder.Remove(item);
            }

            // If creating a new order and cart is now empty, close the window
            if (!_isEditing && _currentOrder.Count == 0)
            {
                this.Close();
            }
        }

        private void orderGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            deleteButton.IsEnabled = orderGrid.SelectedItems.Count > 0;
        }
    }
}
