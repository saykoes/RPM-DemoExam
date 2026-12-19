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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab2027DESaikou
{
    /// <summary>
    /// Логика взаимодействия для ItemCardControl.xaml
    /// </summary>
    public partial class ItemCardControl : UserControl
    {
        public ItemCardControl()
        {
            InitializeComponent();
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is Product p)
            {
                int quantity = p.ProductStocks.Sum(ps => ps.Quantity ?? 0);

                if (quantity <= 5)
                {
                    quantityBox.Text = $"Количество: мало";
                }
                else
                {
                    quantityBox.Text = $"Количество: много";
                }

                if (quantity <= 3)
                {
                    mainBorder.Background = (SolidColorBrush)new BrushConverter().ConvertFrom("#FF8080")!;
                } 
                else
                {
                    mainBorder.Background = Brushes.Transparent;
                }

                /*
                var lastMonthDate = DateTime.Today.AddMonths(-1);

                bool wasOrderedLastMonth = p.ProductStocks.Any(ps =>
                    ps.OrderProducts.Any(op =>
                        op.FkOrder != null &&
                        op.FkOrder.Date.Year == lastMonthDate.Year &&
                        op.FkOrder.Date.Month == lastMonthDate.Month));

                if (!wasOrderedLastMonth)
                {
                    priceBox.Text = $"{p.Price - (p.Price * 0.25)} руб.";
                }

                //var orderPrevMonth = p.ProductStocks.Where(ps => ps.FkProductId == p.PkId && ps.OrderProducts.Where(op => op.FkProductStockId == ps.PkId && op.FkOrder.Date // prev month?)
                */


            }
        }
    }
}
