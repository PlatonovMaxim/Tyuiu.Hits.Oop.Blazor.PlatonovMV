namespace TodoServerApp.Data.Interfaces
{
    // Интерфейс сервиса для работы с товарами и оплатой в БД
    public interface IDateService
    {
        Task<IEnumerable<Taskitem>> GetAllAsyns();
        Task SaveAsync(Taskitem item);
        Task<Taskitem> GetTaskAsync(int id);
        Task DeleteAsync(int id);
        Task PayOrderAsync(int id); // Проведение оплаты через классы PaymentMethod
    }
}
