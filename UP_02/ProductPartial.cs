using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace UP_02
{
    public partial class Products
    {
        // Полный путь к фото товара или заглушке picture.png
        public string FullPhotoPath
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Photo))
                {
                    string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages", Photo);
                    if (File.Exists(path))
                    {
                        return path;
                    }
                }
                return "/Resources/picture.png";
            }
        }

        // Итоговая цена с учетом скидки
        public decimal FinalPrice
        {
            get
            {
                if (Discount > 0)
                {
                    return Price * (100 - Discount) / 100m;
                }
                return Price;
            }
        }

        // Показывать ли старую перечеркнутую цену
        public Visibility OldPriceVisibility => Discount > 0 ? Visibility.Visible : Visibility.Collapsed;

        // Цвет фона карточки по ТЗ: нет на складе -> серый, скидка > 15% -> #483D8B, иначе белый
        public Brush CardBackground
        {
            get
            {
                if (StockQuantity == 0)
                    return Brushes.LightGray;
                if (Discount > 15)
                    return (SolidColorBrush)new BrushConverter().ConvertFrom("#483D8B");
                return Brushes.White;
            }
        }

        // Белый цвет текста на темном фоне (#483D8B) для читаемости
        public Brush CardForeground => (StockQuantity > 0 && Discount > 15) ? Brushes.White : Brushes.Black;

        // Цвет старой перечеркнутой цены (красный по ТЗ, на темном фоне — светло-розовый для читаемости или строго Red)
        public Brush OldPriceForeground => Brushes.Red;
    }
}
