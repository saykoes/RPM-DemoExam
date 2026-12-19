using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Lab2027DESaikou.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Lab2027DESaikou
{
    /// <summary>
    /// Логика взаимодействия для ListWindow.xaml
    /// </summary>
    public partial class ListWindow : Window
    {

        private Lab8ShopSaikouContext _context = new();
        private int _userRoleId = 0; // 1 - admin, 2 - manager, 3 - user
        private User? _user;
        private ObservableCollection<Product> _products = new ObservableCollection<Product>();
        private CollectionViewSource _productsSource;
        private ObservableCollection<OrderProduct>? _currentOrder;
        private OrderWindow? _orderWindow;
        public int FkCategoryId { get; set; } = 0;
        public int PkUserId { get; set; } = 0;
        private bool _isMain = true;

        public ListWindow(User? user, bool isMain = true)
        {
            InitializeComponent();
            DataContext = this; 

            if (user != null)
            {
                _user = user;
                _userRoleId = user.FkRoleId;
                this.Title = user.FkRole.RoleName;

                userName.Text = user.FullName;

                searchFilterDock.Visibility = Visibility.Visible;

                var categories = _context.Categories.ToList();
                categories.Insert(0, new Category
                {
                    PkId = 0,
                    CategoryName = "Без фильтрации"
                });

                categoryBox.ItemsSource = categories;
                FkCategoryId = 0;

                PkUserId = _user.PkId;

                itemsControl.Cursor = Cursors.Hand;

                // admin + manager
                if (_userRoleId <= 2 && isMain)
                {
                    orderListButton.Visibility = Visibility.Visible;
                }

                if (!isMain)
                {
                    Title = "Добавьте товары в заказ";
                    signOutButton.Content = "Отмена";
                    _isMain = false;

                    userName.Visibility = Visibility.Collapsed;
                    userComboBox.Visibility = Visibility.Visible;
                    
                    var users = _context.Users.ToList();

                    userComboBox.ItemsSource = users;
                    
                }
            }

            _productsSource = new CollectionViewSource
            {
                Source = _products
            };

            _productsSource.Filter += ItemsFilter;
            itemsControl.ItemsSource = _productsSource.View;

            LoadItems();
        }

        private void LoadItems()
        {
            if (_context != null)
            {
                _products.Clear();
                var items = _context.Products
                    .Include(p => p.FkManufacturer)
                    .Include(p => p.FkCategory)
                    .Include(p => p.ProductStocks)
                        .ThenInclude(ps => ps.OrderProducts)
                            .ThenInclude(op => op.FkOrder)
                    .AsSplitQuery().ToList();

                foreach (var item in items)
                {
                    _products.Add(item);
                }
            }
        }

        private void ItemsFilter(object sender, FilterEventArgs f)
        {
            if (!(f.Item is Product product))
            {
                f.Accepted = false;
                return;
            }

            bool matchesSearch = true;

            if (!string.IsNullOrEmpty(searchBox.Text))
            {
                string searchText = searchBox.Text.Trim().ToLower();

                bool matchesName = product.ProductName.ToLower().Contains(searchText, StringComparison.OrdinalIgnoreCase);
                bool matchesDesc = product.Description?.ToLower().Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false;

                matchesSearch = matchesName || matchesDesc;
            }

            bool matchesCategory = FkCategoryId == 0 || product.FkCategoryId == FkCategoryId;

            f.Accepted = matchesSearch && matchesCategory;

        }

        private void signOutButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isMain)
            {
                var authWindow = new MainWindow();
                authWindow.Show();
            }
            this.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _context.Dispose();
        }

        private void searchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_productsSource != null && _productsSource.View != null) _productsSource.View.Refresh();
        }

        private void priceBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_productsSource == null || _productsSource.View == null) return;

            _productsSource.SortDescriptions.Clear();

            switch (priceBox.SelectedIndex)
            {
                case 0:
                    break;
                case 1:
                    _productsSource.View.SortDescriptions.Add(
                        new System.ComponentModel.SortDescription("FinalPrice", ListSortDirection.Ascending));
                    break;
                case 2:
                    _productsSource.View.SortDescriptions.Add(
                        new System.ComponentModel.SortDescription("FinalPrice", ListSortDirection.Descending));
                    break;
            }

            _productsSource.View.Refresh();
        }

        private void categoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_productsSource != null && _productsSource.View != null) _productsSource.View.Refresh();
        }

        private void productButton_Click(object sender, RoutedEventArgs e)
        {
            if (_user == null) return;
            if (sender is not Button button || _context == null) return;
            if (button.DataContext is not Product clickedProduct) return;

            var fullProduct = _context.Products
                .Include(p => p.FkManufacturer)
                .Include(p => p.FkCategory)
                .Include(p => p.ProductStocks)
                    .ThenInclude(ps => ps.FkSize)
                .AsSplitQuery()
                .FirstOrDefault(p => p.PkId == clickedProduct.PkId);

            if (fullProduct == null) return;

            var newProductWindow = new ProductWindow(fullProduct, _context, _currentOrder);
            var result = newProductWindow.ShowDialog();

            if (result == false || newProductWindow.SelectedProductStock == null)
            {
                return;
            }

            ProductStock resultPS = newProductWindow.SelectedProductStock;

            if (resultPS.CurrentQuantity == null)
            {
                return;
            }

            var newOrderItem = new OrderProduct
            {
                FkProductStockId = resultPS.PkId,
                FkProductStock = resultPS,
                OrderQuantity = resultPS.CurrentQuantity ?? 0
            };

            if (_currentOrder == null || _currentOrder.Count <= 0)
            {
                _currentOrder = [newOrderItem];

                if (_orderWindow == null || !_orderWindow.IsLoaded)
                {
                    _orderWindow = new OrderWindow(_currentOrder, PkUserId);

                    _orderWindow.OrderSubmitted += RefreshProducts; // uhmm

                    _orderWindow.Show();
                }
                else
                {
                    _orderWindow.Activate(); // Вывести уже открытое окно на передний план
                }
                return;
            }

            _currentOrder.Add(newOrderItem);
        }
        private void RefreshProducts()
        {
            if (!_isMain)
            {
                this.Close();
                return;
            }

            _context.ChangeTracker.Clear();
            LoadItems();
            _productsSource.View?.Refresh();
        }

        private void orderListButton_Click(object sender, RoutedEventArgs e)
        {
            if (_user != null)
            {
                var newOrderListWindow = new OrderListWindow(_user);
                newOrderListWindow.Show();
                this.Close();
            }
        }
    }
}
