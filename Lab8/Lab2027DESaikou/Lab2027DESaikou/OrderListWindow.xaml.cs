using Lab2027DESaikou.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace Lab2027DESaikou
{
    /// <summary>
    /// Логика взаимодействия для OrderListWindow.xaml
    /// </summary>
    public partial class OrderListWindow : Window
    {
        User _user;
        public OrderListWindow(User currentUser)
        {
            InitializeComponent();

            _user = currentUser;
            LoadOrders();
        }

        private void LoadOrders()
        {
            using var db = new Lab8ShopSaikouContext();

            var orders = db.Orders
                    .Include(o => o.FkUser)
                    .Include(o => o.OrderProducts)
                        .ThenInclude(op => op.FkProductStock)
                            .ThenInclude(ps => ps.FkProduct)
                    .Include(o => o.OrderProducts)
                        .ThenInclude(op => op.FkProductStock)
                            .ThenInclude(ps => ps.FkSize)
                    .AsSplitQuery()
                    .ToList();

            orderListGrid.ItemsSource = orders;

        }


        private void cancelButton_Click(object sender, RoutedEventArgs e)
        {
            var newListWindow = new ListWindow(_user);
            newListWindow.Show();
            this.Close();
        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            var newListWindow = new ListWindow(_user, false);
            newListWindow.ShowDialog();
            LoadOrders();
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedOrders = orderListGrid.SelectedItems.Cast<Order>().ToList();
            if (selectedOrders.Count == 0) return;

            string message = selectedOrders.Count == 1
                ? $"Удалить заказ №{selectedOrders[0].PkId}?"
                : $"Удалить выбранные заказы ({selectedOrders.Count} шт.)?";

            if (MessageBox.Show(message, "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            using var db = new Lab8ShopSaikouContext();

            var orderIds = selectedOrders.Select(o => o.PkId).ToList();

            // Load orders with their OrderProducts so EF Core deletes child rows cleanly
            var ordersToDelete = db.Orders
                .Include(o => o.OrderProducts)
                .Where(o => orderIds.Contains(o.PkId))
                .ToList();

            foreach (var order in ordersToDelete)
            {
                db.OrderProducts.RemoveRange(order.OrderProducts);
                db.Orders.Remove(order);
            }

            db.SaveChanges();
            LoadOrders();
        }

        private void contentButton_Click(object sender, RoutedEventArgs e)
        {
            if (orderListGrid.SelectedItem is not Order selectedOrder) return;

            var orderProducts = new ObservableCollection<OrderProduct>(selectedOrder.OrderProducts);
            
            var newOrderEditWindow = new OrderWindow(orderProducts,selectedOrder.FkUserId, true, selectedOrder.PkId, selectedOrder.Date);
            newOrderEditWindow.ShowDialog();
            LoadOrders();
        }

        private void orderListGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int count = orderListGrid.SelectedItems.Count;

            if (count <= 0)
            {
                deleteButton.IsEnabled = false;
                contentButton.IsEnabled = false;
                deleteButton.Content = "Удалить заказ";
            }
            else if (count == 1)
            {
                deleteButton.IsEnabled = true;
                contentButton.IsEnabled = true;
                deleteButton.Content = "Удалить заказ";
            }
            else
            {
                deleteButton.IsEnabled = true;
                contentButton.IsEnabled = false;
                deleteButton.Content = "Удалить заказы";
            }
        }
    }
}
