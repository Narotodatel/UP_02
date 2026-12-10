using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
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

namespace UP_02.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private Products _currentProduct;
        private bool _isEditMode;
        private string _selectedNewImagePath; // Временный путь к выбранному файлу на диске

        public ProductEditWindow(Products product)
        {
            InitializeComponent();
            LoadComboBoxes();

            if (product == null)
            {
                // Режим добавления нового товара
                _isEditMode = false;
                _currentProduct = new Products();
                Title = "Добавление товара";
                PanelProductID.Visibility = Visibility.Collapsed;
                BtnDelete.Visibility = Visibility.Collapsed;

                // Значения по умолчанию
                TxtDiscount.Text = "0";
                TxtStock.Text = "0";
                if (CmbUnit.Items.Count > 0) CmbUnit.SelectedIndex = 0;

                ImgProduct.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/picture.png"));
            }
            else
            {
                // Режим редактирования существующего товара
                _isEditMode = true;
                _currentProduct = product;
                Title = $"Редактирование товара (ID: {product.ProductID})";
                PanelProductID.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Visible;

                FillProductFields();
            }
        }

        private void LoadComboBoxes()
        {
            CmbCategory.ItemsSource = Core.Context.Categories.ToList();
            CmbManufacturer.ItemsSource = Core.Context.Manufacturers.ToList();
            CmbSupplier.ItemsSource = Core.Context.Suppliers.ToList();
            CmbUnit.ItemsSource = Core.Context.Units.ToList();
        }

        private void FillProductFields()
        {
            TxtProductID.Text = _currentProduct.ProductID.ToString();
            TxtArticle.Text = _currentProduct.Article;
            TxtProductName.Text = _currentProduct.ProductName;
            CmbCategory.SelectedValue = _currentProduct.CategoryID;
            CmbManufacturer.SelectedValue = _currentProduct.ManufacturerID;
            CmbSupplier.SelectedValue = _currentProduct.SupplierID;
            CmbUnit.SelectedValue = _currentProduct.UnitID;
            TxtPrice.Text = _currentProduct.Price.ToString("F2");
            TxtStock.Text = _currentProduct.StockQuantity.ToString();
            TxtDiscount.Text = _currentProduct.Discount.ToString();
            TxtDescription.Text = _currentProduct.Description;

            LoadPreviewImage(_currentProduct.FullPhotoPath);
        }

        private void LoadPreviewImage(string path)
        {
            try
            {
                if (path.StartsWith("/Resources/"))
                {
                    ImgProduct.Source = new BitmapImage(new Uri("pack://application:,,," + path));
                }
                else if (File.Exists(path))
                {
                    // Читаем через MemoryStream, чтобы файл не блокировался процессом при удалении/перезаписи
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(path);
                    bitmap.EndInit();
                    ImgProduct.Source = bitmap;
                }
            }
            catch
            {
                ImgProduct.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/picture.png"));
            }
        }

        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Title = "Выберите изображение товара",
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (openDialog.ShowDialog() == true)
            {
                _selectedNewImagePath = openDialog.FileName;
                LoadPreviewImage(_selectedNewImagePath);
            }
        }

        // Изменение размера изображения до 300x200 пикселей и сохранение в папку приложения
        private string SaveResizedImage(string sourceFilePath)
        {
            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");
            if (!Directory.Exists(imagesFolder))
            {
                Directory.CreateDirectory(imagesFolder);
            }

            string newFileName = $"{Guid.NewGuid()}.jpg";
            string destinationPath = Path.Combine(imagesFolder, newFileName);

            BitmapImage original = new BitmapImage();
            original.BeginInit();
            original.UriSource = new Uri(sourceFilePath);
            original.CacheOption = BitmapCacheOption.OnLoad;
            original.EndInit();

            // Ограничение размера фото: 300x200 пикселей
            TransformedBitmap resized = new TransformedBitmap(
                original,
                new ScaleTransform(300.0 / original.PixelWidth, 200.0 / original.PixelHeight));

            JpegBitmapEncoder encoder = new JpegBitmapEncoder { QualityLevel = 90 };
            encoder.Frames.Add(BitmapFrame.Create(resized));

            using (FileStream fs = new FileStream(destinationPath, FileMode.Create))
            {
                encoder.Save(fs);
            }

            return newFileName;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация обязательных полей
            if (string.IsNullOrWhiteSpace(TxtArticle.Text) ||
                string.IsNullOrWhiteSpace(TxtProductName.Text) ||
                CmbCategory.SelectedValue == null ||
                CmbManufacturer.SelectedValue == null ||
                CmbSupplier.SelectedValue == null ||
                CmbUnit.SelectedValue == null)
            {
                MessageBox.Show(
                    "Заполните все обязательные поля, отмеченные символом *.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Проверка цены (может содержать сотые части, не может быть отрицательной)
            string priceInput = TxtPrice.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(priceInput, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show(
                    "Укажите корректную неотрицательную цену товара (например, 15490.50).",
                    "Ошибка ввода цены",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Проверка количества на складе (целое, >= 0)
            if (!int.TryParse(TxtStock.Text.Trim(), out int stock) || stock < 0)
            {
                MessageBox.Show(
                    "Количество на складе должно быть целым неотрицательным числом.",
                    "Ошибка ввода количества",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Проверка скидки (0 - 100%)
            if (!int.TryParse(TxtDiscount.Text.Trim(), out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show(
                    "Размер действующей скидки должен быть целым числом от 0 до 100.",
                    "Ошибка ввода скидки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Проверка уникальности артикула
            string article = TxtArticle.Text.Trim();
            bool articleExists = Core.Context.Products.Any(p => p.Article == article && p.ProductID != _currentProduct.ProductID);
            if (articleExists)
            {
                MessageBox.Show(
                    "Товар с таким артикулом уже существует в базе данных. Укажите уникальный артикул.",
                    "Дубликат артикула",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            try
            {
                // Обработка загрузки нового изображения и удаление старого
                if (!string.IsNullOrEmpty(_selectedNewImagePath))
                {
                    string oldPhoto = _currentProduct.Photo;
                    string savedFileName = SaveResizedImage(_selectedNewImagePath);
                    _currentProduct.Photo = savedFileName;

                    // Удаляем старое фото из папки приложения, если оно было
                    if (_isEditMode && !string.IsNullOrWhiteSpace(oldPhoto))
                    {
                        string oldFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages", oldPhoto);
                        if (File.Exists(oldFilePath))
                        {
                            try { File.Delete(oldFilePath); } catch { }
                        }
                    }
                }

                _currentProduct.Article = article;
                _currentProduct.ProductName = TxtProductName.Text.Trim();
                _currentProduct.CategoryID = (int)CmbCategory.SelectedValue;
                _currentProduct.ManufacturerID = (int)CmbManufacturer.SelectedValue;
                _currentProduct.SupplierID = (int)CmbSupplier.SelectedValue;
                _currentProduct.UnitID = (int)CmbUnit.SelectedValue;
                _currentProduct.Price = Math.Round(price, 2);
                _currentProduct.StockQuantity = stock;
                _currentProduct.Discount = discount;
                _currentProduct.Description = TxtDescription.Text.Trim();
                if (!_isEditMode)
                {
                    // Автоматический расчет следующего ID (+1 к максимальному в БД)
                    int nextId = Core.Context.Products.Any() ? Core.Context.Products.Max(p => p.ProductID) + 1 : 1;
                    _currentProduct.ProductID = nextId;
                    Core.Context.Products.Add(_currentProduct);
                }
                Core.Context.SaveChanges();
                MessageBox.Show(
                "Данные о товаре успешно сохранены.",
                "Успех",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                $"Не удалось сохранить товар: {ex.Message}",
                "Ошибка базы данных",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            }
        }
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!_isEditMode) return;
            // Запрет удаления товара, который присутствует в заказах
            bool isInOrder = Core.Context.OrderItems.Any(oi => oi.ProductID == _currentProduct.ProductID);
            if (isInOrder)
            {
                MessageBox.Show(
                "Удаление невозможно: данный товар присутствует в одном или нескольких заказах.",
                "Операция запрещена",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
                return;
            }
            var confirm = MessageBox.Show(
            $"Вы действительно хотите безвозвратно удалить товар «{_currentProduct.ProductName}»?",
            "Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
            if (confirm == MessageBoxResult.Yes)
            {
                try
                {
                    string photoToDelete = _currentProduct.Photo;
                    Core.Context.Products.Remove(_currentProduct);
                    Core.Context.SaveChanges();
                    if (!string.IsNullOrWhiteSpace(photoToDelete))
                    {
                        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages", photoToDelete);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                    }
                    MessageBox.Show(
                    "Товар успешно удален.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                    $"Ошибка при удалении товара: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                }
            }
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
