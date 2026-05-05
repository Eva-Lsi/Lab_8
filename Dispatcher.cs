// Диспетчер представляет пользовательский интерфейс. Он является коллегой и не
// взаимодействует напрямую с очередью или принтером. При необходимости он отдаёт команду
// посреднику «ProcessQueue» для запуска печати всей очереди.
namespace Lab8
{
    public class Dispatcher : Colleague
    {
        public void ProcessQueue()
        {
            Mediator.Notify(this, "ProcessQueue");
        }
    }
}