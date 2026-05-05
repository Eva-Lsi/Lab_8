// Точка входа в приложение. Создаёт коллег, посредника и документы, имитирует очереди печати.
// Демонстрирует сценарии: успешная печать, ошибка и восстановление, проверка финального состояния
// — как указано в задании в конце методички.

namespace Lab8
{
    internal class Program
    {
        static void Main()
        {
            var printer = new Printer();
            var queue = new PrintQueue();
            var logger = new Logger();
            var mediator = new PrintSystemMediator(printer, queue, logger);

            var dispatcher = new Dispatcher();
            dispatcher.SetMediator(mediator);

            var doc1 = new Document("Документ 1");
            doc1.SetMediator(mediator);
            var doc2 = new Document("Документ 2");
            doc2.SetMediator(mediator);
            var doc3 = new Document("Документ 3");
            doc3.SetMediator(mediator);

            // Добавляем документы в очередь
            doc1.AddToQueue();
            doc2.AddToQueue();
            doc3.AddToQueue();

            // Обрабатываем два документа (успешно)
            dispatcher.ProcessQueue(); // печать doc1
            dispatcher.ProcessQueue(); // печать doc2

            // Моделируем ошибку печати doc3
            printer.SimulateFailure = true;
            dispatcher.ProcessQueue(); // печать doc3 с ошибкой
            doc3.Print();              // повторная попытка печати
            dispatcher.ProcessQueue(); // окончательная обработка doc3

            // Проверяем финальные состояния
            Console.WriteLine($"Состояние '{doc1.Title}': {doc1.State.GetType().Name}");
            Console.WriteLine($"Состояние '{doc3.Title}': {doc3.State.GetType().Name}");
        }
    }
}