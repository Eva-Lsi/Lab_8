// Конкретный посредник содержит ссылки на все коллег и реализует алгоритм взаимодействия.
// Он подписывает коллег на себя и обрабатывает события, поступающие через Notify.
// Внутри метода Notify реализованы все сценарии: добавление в очередь, запуск печати,
// обработка успеха/ошибки и обработка команды «печать всей очереди».
// Благодаря посреднику коллеги не знают друг о друге, а все изменения состояний документа
// выполняются централизованно (например, переход в PrintingState перед печатью).

namespace Lab8
{
    public class PrintSystemMediator : IMediator
    {
        private readonly Printer _printer;
        private readonly PrintQueue _queue;
        private readonly Logger _logger;

        public PrintSystemMediator(Printer printer, PrintQueue queue, Logger logger)
        {
            _printer = printer;
            _queue = queue;
            _logger = logger;
            // При создании посредник назначает себя каждому коллеге.
            _printer.SetMediator(this);
            _queue.SetMediator(this);
            _logger.SetMediator(this);
        }

        public void Notify(Colleague sender, string ev, Document document = null)
        {
            switch (ev)
            {
                // Документ (через состояние) хочет попасть в очередь.
                case "AddToQueue":
                    _queue.EnqueueItem(document);
                    break;
                // Очередь сообщает, что документ добавлен, — логируем.
                case "Enqueued":
                    _logger.WriteMessage($"Документ '{document.Title}' помещен в очередь.");
                    break;
                // Документ (через состояние) хочет печататься.
                case "RequestPrint":
                    // Меняем состояние документа на «Печатается» (FSM).
                    document.SetState(new PrintingState());
                    // Передаём документ принтеру для физической печати.
                    _printer.StartPrint(document);
                    break;
                // Диспетчер дал команду обработать всю очередь.
                case "ProcessQueue":
                    if (_queue.IsEmpty)
                    {
                        _logger.WriteMessage("Очередь пуста.");
                        return;
                    }
                    var nextDoc = _queue.DequeueItem();
                    nextDoc.SetMediator(this); // документ тоже коллега, назначаем ему посредника.
                    nextDoc.Print(); // Запускаем цепочку: состояние -> посредник.
                    break;
                // Принтер сообщил об успешной печати.
                case "PrintSuccess":
                    document.CompletePrinting();
                    _logger.WriteMessage($"Успешно напечатан '{document.Title}'.");
                    break;
                // Принтер сообщил об ошибке.
                case "PrintFailed":
                    document.FailPrinting();
                    _logger.WriteMessage($"ОШИБКА печати '{document.Title}'.");
                    break;
            }
        }
    }
}