using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UP_02.Windows;

namespace UP_02.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        public static bool IsOrderWindowOpen = false;

        public OrdersPage()
        {
            InitializeComponent();

            // Кнопка добавления заказа доступна только Администратору (RoleID == 1)
            if (MainWindow.CurrentUser?.RoleID == 1)
            {
                BtnAddOrder.Visibility = Visibility.Visible;
            }

            UpdateOrdersList();
        }

        public void UpdateOrdersList()
        {
            LvOrders.ItemsSource = Core.Context.Orders.OrderBy(o => o.OrderNumber).ToList();
        }

        // Редактирование заказа по клику на карточку (только для Администратора)
        private void LvOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainWindow.CurrentUser?.RoleID != 1) return;

            var selectedOrder = LvOrders.SelectedItem as Orders;
            if (selectedOrder == null) return;

            LvOrders.SelectedItem = null;

            if (IsOrderWindowOpen)
            {
                MessageBox.Show(
                    "Окно добавления или редактирования заказа уже открыто.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var editWindow = new OrderEditWindow(selectedOrder);
            editWindow.Closed += (s, args) => { IsOrderWindowOpen = false; UpdateOrdersList(); };
            IsOrderWindowOpen = true;
            editWindow.Show();
        }

        // Добавление нового заказа (только для Администратора)
        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (IsOrderWindowOpen)
            {
                MessageBox.Show(
                    "Окно добавления или редактирования заказа уже открыто.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var addWindow = new OrderEditWindow(null);
            addWindow.Closed += (s, args) => { IsOrderWindowOpen = false; UpdateOrdersList(); };
            IsOrderWindowOpen = true;
            addWindow.Show();
        }
    }
}
