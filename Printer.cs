// Принтер — конкретный коллега. Он знает только посредника и умеет отправлять
// события о результате печати (успех или ошибка) через Notify.
// В соответствии с описанием, принтер не меняет состояние документа напрямую,
// а лишь сообщает посреднику о результате печати.

namespace Lab8
{
    public class Printer : Colleague
    {
        public bool SimulateFailure { get; set; } = false;

        public void StartPrint(Document document)
        {
            Console.WriteLine($"  [Принтер] Физическая печать '{document.Title}'...");
            if (SimulateFailure)
            {
                SimulateFailure = false;
                // Сообщаем посреднику о неудаче.
                Mediator.Notify(this, "PrintFailed", document);
            }
            else
            {
                // Сообщаем посреднику об успешной печати.
                Mediator.Notify(this, "PrintSuccess", document);
            }
        }
    }
}