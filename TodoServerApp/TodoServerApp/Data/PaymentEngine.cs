using System;
using System.Collections.Generic;
using System.Linq;

namespace TodoServerApp.Data
{
    // Интерфейс для отправки чека (как в Спринте 4-5)
    public interface IReceiptable
    {
        string SendReceipt(string email);
    }

    // Базовый класс способа оплаты (вариант 16)
    public class PaymentMethod
    {
        public int PaymentMethodId { get; set; }
        public string MethodName { get; set; }
        public decimal MinAmount { get; set; }
        public decimal Commission { get; set; }
        public string Currency { get; set; } = "RUB";
        public bool IsActive { get; set; } = true;

        // Событие уведомления об операции
        public event Action<string>? PaymentNotification;

        public PaymentMethod(int id, string name, decimal minAmount, decimal commission)
        {
            PaymentMethodId = id;
            MethodName = name;
            MinAmount = minAmount;
            Commission = commission;
        }

        // Расчет комиссии в рублях
        public decimal CalculateCommission(decimal amount) => amount * Commission / 100m;

        // Виртуальная проверка минимальной суммы (переопределяется в банке)
        public virtual bool CheckMinimumAmount(decimal amount) => amount >= MinAmount;

        // Основной метод проведения оплаты: возвращает (успех, текст для пользователя)
        public virtual (bool Success, string Message) ProcessPayment(decimal amount)
        {
            if (!IsActive)
                return (false, $"Способ «{MethodName}» сейчас отключен.");

            if (!CheckMinimumAmount(amount))
                return (false, $"Сумма {amount} {Currency} меньше минимума для «{MethodName}» ({MinAmount} {Currency}).");

            decimal comm = CalculateCommission(amount);
            string msg = $"Оплачено {amount} {Currency} через «{MethodName}» (комиссия: {comm:F2} {Currency}).";
            PaymentNotification?.Invoke(msg);
            return (true, msg);
        }

        public virtual string GetPaymentDetails()
        {
            return $"{MethodName} | Мин: {MinAmount} {Currency} | Комиссия: {Commission}%";
        }
    }

    // Наследник 1: Онлайн-оплата (СБП и шлюзы)
    public class OnlinePayment : PaymentMethod, IReceiptable
    {
        public string PaymentUrl { get; set; }
        public bool IsSslSecured => !string.IsNullOrEmpty(PaymentUrl) && PaymentUrl.StartsWith("https");

        public OnlinePayment(int id, string name, decimal minAmount, decimal commission, string url)
            : base(id, name, minAmount, commission)
        {
            PaymentUrl = url;
        }

        // Переопределение оплаты с проверкой URL (требование варианта 16)
        public override (bool Success, string Message) ProcessPayment(decimal amount)
        {
            if (!IsSslSecured)
                return (false, "Ошибка безопасности: ссылка оплаты не использует HTTPS.");

            var res = base.ProcessPayment(amount);
            if (!res.Success) return res;

            return (true, $"{res.Message} Шлюз: {PaymentUrl}");
        }

        // Явная реализация интерфейса отправки чека
        string IReceiptable.SendReceipt(string email) => $"Электронный чек отправлен на {email}.";

        public override string GetPaymentDetails() => $"{base.GetPaymentDetails()} | URL: {PaymentUrl}";
    }

    // Наследник 2: Банковский перевод
    public class BankTransfer : PaymentMethod
    {
        public string BankData { get; set; }

        public BankTransfer(int id, string name, decimal minAmount, decimal commission, string bankData)
            : base(id, name, minAmount, commission)
        {
            BankData = bankData;
        }

        // Переопределение проверки минимума с учетом вычета комиссии (требование варианта 16)
        public override bool CheckMinimumAmount(decimal amount)
        {
            return (amount - CalculateCommission(amount)) >= MinAmount;
        }

        public override (bool Success, string Message) ProcessPayment(decimal amount)
        {
            var res = base.ProcessPayment(amount);
            if (!res.Success)
                return (false, $"Не проходит минимум банка (с учетом комиссии {Commission}% должно остаться от {MinAmount} RUB).");

            return (true, $"{res.Message} Реквизиты: {BankData}");
        }
    }

    // Наследник 3: Наличные
    public class CashPayment : PaymentMethod
    {
        public string CashPickupPoint { get; set; }

        public CashPayment(int id, string name, decimal minAmount, decimal commission, string point)
            : base(id, name, minAmount, commission)
        {
            CashPickupPoint = point;
        }

        // Переопределение деталей с точкой выдачи (требование варианта 16)
        public override string GetPaymentDetails()
        {
            return $"{base.GetPaymentDetails()} | Точка: {CashPickupPoint}";
        }
    }

    // Наследник 4: Банковская карта (наследуется от OnlinePayment)
    public class CardPayment : OnlinePayment
    {
        public string CardNumber { get; set; }
        public decimal CashbackPercent { get; set; } = 1.5m;

        public CardPayment(int id, string name, decimal minAmount, decimal commission, string url, string cardNumber)
            : base(id, name, minAmount, commission, url)
        {
            CardNumber = cardNumber;
        }

        public override (bool Success, string Message) ProcessPayment(decimal amount)
        {
            var res = base.ProcessPayment(amount);
            if (!res.Success) return res;

            decimal cashback = amount * CashbackPercent / 100m;
            return (true, $"{res.Message} Карта {CardNumber}, кэшбэк: {cashback:F2} {Currency}.");
        }
    }

    // Фабрика способов оплаты (хранит список всех доступных вариантов)
    public static class PaymentRegistry
    {
        public static List<PaymentMethod> GetMethods() => new()
        {
            new CardPayment(1, "Банковская карта", 100, 2.0m, "https://securepay.ru", "2200-****-****-1234"),
            new OnlinePayment(2, "СБП (Система быстрых платежей)", 10, 0.7m, "https://example.ru"),
            new BankTransfer(3, "Банковский перевод", 500, 1.5m, "ПАО Сбербанк, Р/С 407..."),
            new CashPayment(4, "Наличные на кассе", 50, 0m, "Касса №1 (ул. Мира, 10)")
        };
    }
}
