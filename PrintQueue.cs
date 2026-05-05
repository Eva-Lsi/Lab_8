// Очередь печати — конкретный коллега, ответственная за хранение документов.
// Она не взаимодействует напрямую ни с принтером, ни с логгером — вместо этого отправляет
// событие "Enqueued" посреднику после добавления документа.
using System.Collections.Generic;

namespace Lab8
{
    public class PrintQueue : Colleague
    {
        private readonly Queue<Document> _queue = new Queue<Document>();

        public void EnqueueItem(Document document)
        {
            _queue.Enqueue(document);
            // Документ помещен в очередь; уведомляем посредника.
            Mediator.Notify(this, "Enqueued", document);
        }

        public bool IsEmpty => _queue.Count == 0;

        public Document DequeueItem()
        {
            return _queue.Dequeue();
        }
    }
}