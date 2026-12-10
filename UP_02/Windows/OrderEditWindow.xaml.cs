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
using System.Windows.Shapes;

namespace UP_02.Windows
{
    /// <summary>
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private Orders _currentOrder;
        private bool _isEditMode;

        public OrderEditWindow(Orders order)
        {
            InitializeComponent();
            LoadComboBoxes();

            if (order == null)
            {
                _isEditMode = false;
                _currentOrder = new Orders();
                Title = "Добавление заказа";
                BtnDelete.Visibility = Visibility.Collapsed;

                // Автоподстановка следующего номера заказа и кода получения
                int nextNumber = Core.Context.Orders.Any() ? Core.Context.Orders.Max(o => o.OrderNumber) + 1 : 1;
                int nextCode = Core.Context.Orders.Any() ? Core.Context.Orders.Max(o => o.PickupCode) + 1 : 901;

                TxtOrderNumber.Text = nextNumber.ToString();
                TxtPickupCode.Text = nextCode.ToString();
                DpOrderDate.SelectedDate = DateTime.Today;
                DpDeliveryDate.SelectedDate = DateTime.Today.AddDays(3);
                if (CmbStatus.Items.Count > 0) CmbStatus.SelectedIndex = 0;
            }
            else
            {
                _isEditMode = true;
                _currentOrder = order;
                Title = $"Редактирование заказа №{order.OrderNumber}";
                BtnDelete.Visibility = Visibility.Visible;

                TxtOrderNumber.Text = order.OrderNumber.ToString();
                CmbStatus.SelectedValue = order.StatusID;
                CmbPickupPoint.SelectedValue = order.PickupPointID;
                CmbClient.SelectedValue = order.UserID;
                DpOrderDate.SelectedDate = order.OrderDate;
                DpDeliveryDate.SelectedDate = order.DeliveryDate;
                TxtPickupCode.Text = order.PickupCode.ToString();
            }
        }

        private void LoadComboBoxes()
        {
            CmbStatus.ItemsSource = Core.Context.OrderStatuses.ToList();
            CmbPickupPoint.ItemsSource = Core.Context.PickupPoints.ToList();
            CmbClient.ItemsSource = Core.Context.Users.ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtOrderNumber.Text.Trim(), out int orderNumber) || orderNumber <= 0)
            {
                MessageBox.Show("Укажите корректный числовой артикул (номер заказа).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtPickupCode.Text.Trim(), out int pickupCode) || pickupCode <= 0)
            {
                MessageBox.Show("Укажите корректный числовой код получения.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbStatus.SelectedValue == null || CmbPickupPoint.SelectedValue == null || CmbClient.SelectedValue == null ||
                DpOrderDate.SelectedDate == null || DpDeliveryDate.SelectedDate == null)
            {
                MessageBox.Show("Заполните все обязательные поля, отмеченные символом *.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DpDeliveryDate.SelectedDate < DpOrderDate.SelectedDate)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты оформления заказа.", "Ошибка дат", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool numberExists = Core.Context.Orders.Any(o => o.OrderNumber == orderNumber && o.OrderID != _currentOrder.OrderID);
            if (numberExists)
            {
                MessageBox.Show("Заказ с таким артикулом (номером) уже существует.", "Дубликат номера", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                _currentOrder.OrderNumber = orderNumber;
                _currentOrder.StatusID = (int)CmbStatus.SelectedValue;
                _currentOrder.PickupPointID = (int)CmbPickupPoint.SelectedValue;
                _currentOrder.UserID = (int)CmbClient.SelectedValue;
                _currentOrder.OrderDate = DpOrderDate.SelectedDate.Value;
                _currentOrder.DeliveryDate = DpDeliveryDate.SelectedDate.Value;
                _currentOrder.PickupCode = pickupCode;

                if (!_isEditMode)
                {
                    Core.Context.Orders.Add(_currentOrder);
                }

                Core.Context.SaveChanges();

                MessageBox.Show("Данные заказа успешно сохранены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении заказа: {ex.Message}", "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!_isEditMode) return;

            var confirm = MessageBox.Show(
                $"Вы действительно хотите удалить заказ №{_currentOrder.OrderNumber}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.Yes)
            {
                try
                {
                    // Удаляем позиции заказа и сам заказ (в БД настроено каскадное удаление, но чистим и в контексте)
                    var items = Core.Context.OrderItems.Where(oi => oi.OrderID == _currentOrder.OrderID).ToList();
                    foreach (var item in items)
                    {
                        Core.Context.OrderItems.Remove(item);
                    }

                    Core.Context.Orders.Remove(_currentOrder);
                    Core.Context.SaveChanges();

                    MessageBox.Show("Заказ успешно удален.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось удалить заказ: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}