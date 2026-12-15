using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    // Модель товара/заказа для хранения в базе данных
    public class Taskitem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название товара")]
        public string? Title { get; set; } // Название товара

        [Required(ErrorMessage = "Введите описание или артикул")]
        public string? Description { get; set; } // Описание / категория товара

        [Range(1, 10000000, ErrorMessage = "Цена должна быть больше 0")]
        public decimal Price { get; set; } = 500; // Цена за штуку (RUB)

        [Range(1, 10000, ErrorMessage = "Количество от 1 до 10000")]
        public int Quantity { get; set; } = 1; // Количество на складе / в заказе

        public string PaymentType { get; set; } = "Банковская карта"; // Выбранный способ оплаты

        public bool IsPaid { get; set; } = false; // Оплачен ли товар

        public string? PaymentLog { get; set; } // Сообщение после проведения оплаты

        public DateTime? CreatedDate { get; set; }
        public DateTime? FinishDate { get; set; }

        // Итоговая сумма за все единицы товара
        public decimal TotalSum => Price * Quantity;
    }
}
