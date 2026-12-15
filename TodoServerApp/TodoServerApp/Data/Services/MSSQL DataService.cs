using Microsoft.EntityFrameworkCore;
using TodoServerApp.Data.Interfaces;

namespace TodoServerApp.Data.Services
{
    // Реализация сервиса работы с MS SQL Server
    public class MSSQLDataService(ApplicationDbContext context) : IDateService
    {
        public async Task<IEnumerable<Taskitem>> GetAllAsyns()
        {
            return await context.Taskitems.ToArrayAsync();
        }

        public async Task SaveAsync(Taskitem taskItem)
        {
            if (taskItem.Id == 0)
            {
                taskItem.CreatedDate = DateTime.Now;
                await context.Taskitems.AddAsync(taskItem);
            }
            else
            {
                context.Taskitems.Update(taskItem);
            }
            await context.SaveChangesAsync();
        }

        public async Task<Taskitem> GetTaskAsync(int id)
        {
            return await context.Taskitems.FirstAsync(x => x.Id == id);
        }

        public async Task DeleteAsync(int id)
        {
            var taskItem = await context.Taskitems.FirstAsync(x => x.Id == id);
            context.Taskitems.Remove(taskItem);
            await context.SaveChangesAsync();
        }

        // Проводим оплату выбранного товара через полиморфный метод ProcessPayment
        public async Task PayOrderAsync(int id)
        {
            var item = await context.Taskitems.FirstAsync(x => x.Id == id);
            if (item.IsPaid) return;

            // Ищем нужный объект наследника PaymentMethod по названию
            var method = PaymentRegistry.GetMethods()
                .FirstOrDefault(m => m.MethodName == item.PaymentType)
                ?? PaymentRegistry.GetMethods().First();

            // Запускаем полиморфную оплату (сработает логика карты, банка, СБП или наличных)
            var result = method.ProcessPayment(item.TotalSum);

            item.IsPaid = result.Success;
            item.PaymentLog = result.Message;
            if (result.Success)
                item.FinishDate = DateTime.Now;

            await context.SaveChangesAsync();
        }
    }
}
