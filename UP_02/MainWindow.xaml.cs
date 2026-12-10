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
using UP_02.Pages;

namespace UP_02
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Хранение текущего авторизованного пользователя (null — если гость или не вошел)
        public static Users CurrentUser { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            // При запуске первым открывается окно входа
            MainFrame.Navigate(new AuthPage());
        }

        // Обновление шапки при переходе между страницами
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            // На странице авторизации скрываем ФИО и кнопки выхода/назад
            if (e.Content is AuthPage)
            {
                TxtUserFullName.Text = string.Empty;
                BtnLogout.Visibility = Visibility.Collapsed;
                BtnBack.Visibility = Visibility.Collapsed;
            }
            else
            {
                // Отображаем ФИО авторизованного пользователя или статус Гостя
                TxtUserFullName.Text = CurrentUser != null ? CurrentUser.FullName : "Гость";
                BtnLogout.Visibility = Visibility.Visible;

                // Кнопку "Назад" показываем только если есть куда возвращаться (кроме возврата на экран входа)
                BtnBack.Visibility = (MainFrame.CanGoBack && !(e.Content is ProductsPage))
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser = null;
            // Очищаем историю переходов и возвращаемся на экран входа
            while (MainFrame.CanGoBack)
            {
                MainFrame.RemoveBackEntry();
            }
            MainFrame.Navigate(new AuthPage());
        }
    }
}
