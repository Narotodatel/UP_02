using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_02
{
    public partial class Orders
    {
        // Формирует строку для заголовка карточки заказа: номер и состав (артикулы и кол-во)
        public string OrderArticleDisplay
        {
            get
            {
                if (OrderItems != null && OrderItems.Any())
                {
                    string items = string.Join(", ", OrderItems.Select(oi => $"{oi.Products.Article} ({oi.Quantity} шт.)"));
                    return $"Заказ №{OrderNumber} | Состав: {items}";
                }
                return $"Заказ №{OrderNumber}";
            }
        }
    }
}
