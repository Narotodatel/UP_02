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
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        public static bool IsEditWindowOpen = false;

        public ProductsPage()
        {
            InitializeComponent();
            ConfigureAccessByRole();
            UpdateProductsList();
        }

        private void ConfigureAccessByRole()
        {
            var user = MainWindow.CurrentUser;

            // Гость (null) или Авторизированный клиент (RoleID == 3)
            if (user == null || user.RoleID == 3)
            {
                FilterPanel.Visibility = Visibility.Collapsed;
                BtnOrders.Visibility = Visibility.Collapsed;
                BtnAddProduct.Visibility = Visibility.Collapsed;
                BtnDeleteProduct.Visibility = Visibility.Collapsed;
            }
            else if (user.RoleID == 2)
            {
                FilterPanel.Visibility = Visibility.Visible;
                BtnOrders.Visibility = Visibility.Visible;
                BtnAddProduct.Visibility = Visibility.Collapsed;
                BtnDeleteProduct.Visibility = Visibility.Collapsed;
            }

            else if (user.RoleID == 1)
            {
                FilterPanel.Visibility = Visibility.Visible;
                BtnOrders.Visibility = Visibility.Visible;
                BtnAddProduct.Visibility = Visibility.Visible;
                BtnDeleteProduct.Visibility = Visibility.Visible;
            }
        }

        // Обновление списка товаров с учетом поиска, фильтра и сортировки
        public void UpdateProductsList()
        {
            if (LvProducts == null) return;

            var allProducts = Core.Context.Products.ToList();
            IEnumerable<Products> filtered = allProducts;

            string searchText = TxtSearch?.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                string[] keywords = searchText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                filtered = filtered.Where(p =>
                {
                    string combinedData = $"{p.Article} {p.ProductName} {p.Description} " +
                                          $"{p.Categories?.CategoryName} {p.Manufacturers?.ManufacturerName} " +
                                          $"{p.Suppliers?.SupplierName} {p.Units?.UnitName}".ToLower();
                    return keywords.All(word => combinedData.Contains(word));
                });
            }

            if (CmbDiscountFilter != null && CmbDiscountFilter.SelectedIndex > 0)
            {
                switch (CmbDiscountFilter.SelectedIndex)
                {
                    case 1: 
                        filtered = filtered.Where(p => p.Discount >= 0 && p.Discount < 12);
                        break;
                    case 2: 
                        filtered = filtered.Where(p => p.Discount >= 12 && p.Discount < 19);
                        break;
                    case 3: 
                        filtered = filtered.Where(p => p.Discount >= 19);
                        break;
                }
            }

            if (CmbSort != null && CmbSort.SelectedIndex > 0)
            {
                switch (CmbSort.SelectedIndex)
                {
                    case 1: filtered = filtered.OrderBy(p => p.FinalPrice); break;
                    case 2: filtered = filtered.OrderByDescending(p => p.FinalPrice); break;
                    case 3: filtered = filtered.OrderBy(p => p.StockQuantity); break;
                    case 4: filtered = filtered.OrderByDescending(p => p.StockQuantity); break;
                    case 5: filtered = filtered.OrderBy(p => p.Discount); break;
                    case 6: filtered = filtered.OrderByDescending(p => p.Discount); break;
                }
            }

            var resultList = filtered.ToList();
            LvProducts.ItemsSource = resultList;

            if (TxtCount != null)
            {
                TxtCount.Text = $"Показано: {resultList.Count} из {allProducts.Count}";
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => UpdateProductsList();
        private void CmbDiscountFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateProductsList();
        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateProductsList();

        private void LvProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainWindow.CurrentUser?.RoleID != 1) return;

            var selectedProduct = LvProducts.SelectedItem as Products;
            if (selectedProduct == null) return;

            LvProducts.SelectedItem = null;

            if (IsEditWindowOpen)
            {
                MessageBox.Show(
                    "Окно добавления или редактирования товара уже открыто. Закройте его перед открытием нового.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var editWindow = new ProductEditWindow(selectedProduct);
            editWindow.Closed += (s, args) => { IsEditWindowOpen = false; UpdateProductsList(); };
            IsEditWindowOpen = true;
            editWindow.Show();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (IsEditWindowOpen)
            {
                MessageBox.Show(
                    "Окно добавления или редактирования товара уже открыто. Закройте его перед открытием нового.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var addWindow = new ProductEditWindow(null);
            addWindow.Closed += (s, args) => { IsEditWindowOpen = false; UpdateProductsList(); };
            IsEditWindowOpen = true;
            addWindow.Show();
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Для удаления товара откройте его карточку или выберите нужный товар.",
                "Информация",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Переход на страницу заказов OrdersPage (Модуль 4)
            // NavigationService.Navigate(new OrdersPage());
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible)
            {
                UpdateProductsList();
            }
        }
    }
}
