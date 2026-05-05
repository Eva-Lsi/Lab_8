// Интерфейс состояния определяет набор действий, которые может выполнить документ.
// Контекст (Document) хранит ссылку на объект состояния и делегирует ему операции.
// Каждое конкретное состояние реализует собственное поведение и может переводить
// документ в другое состояние, не полагаясь на проверку состояния в контексте.
namespace Lab8
{
    public interface IState
    {
        void AddToQueue(Document document);
        void Print(Document document);
        void CompletePrinting(Document document);
        void FailPrinting(Document document);
    }

    // Состояние "Новый". Документ только что создан и может быть добавлен в очередь или отправлен на печать.
    public class NewState : IState
    {
        public void AddToQueue(Document document)
        {
            // Коллега (Document) через состояние уведомляет посредника о добавлении в очередь
            // . Контекст не знает, как добавлять себя в очередь —
            // это делает посредник PrintSystemMediator.
            document.MediatorAccessor.Notify(document, "AddToQueue", document);
        }

        public void Print(Document document)
        {
            // Запрос на печать передаётся посреднику, который устанавливает состояние "Printing"
            // и запускает принтер.
            document.MediatorAccessor.Notify(document, "RequestPrint", document);
        }

        public void CompletePrinting(Document document) { }

        public void FailPrinting(Document document) { }
    }

    // Состояние "Печатается". Документ находится в процессе печати.
    public class PrintingState : IState
    {
        public void AddToQueue(Document document) { }

        public void Print(Document document) { }

        public void CompletePrinting(Document document)
        {
            // После успешной печати переходим в состояние Done.
            document.SetState(new DoneState());
        }

        public void FailPrinting(Document document)
        {
            // При ошибке печати переходим в состояние Error.
            document.SetState(new ErrorState());
        }
    }

    // Состояние "Готово". Печать завершена, дополнительных действий нет.
    public class DoneState : IState
    {
        public void AddToQueue(Document document) { }

        public void Print(Document document) { }

        public void CompletePrinting(Document document) { }

        public void FailPrinting(Document document) { }
    }

    // Состояние "Ошибка". Позволяет добавить документ обратно в очередь или перезапустить печать.
    public class ErrorState : IState
    {
        public void AddToQueue(Document document)
        {
            // Сначала переводим в состояние New, затем отправляем в очередь через посредника.
            document.SetState(new NewState());
            document.MediatorAccessor.Notify(document, "AddToQueue", document);
        }

        public void Print(Document document)
        {
            // Переводим документ в состояние New и сразу отправляем в очередь на печать.
            document.SetState(new NewState());
            document.MediatorAccessor.Notify(document, "AddToQueue", document);
        }

        public void CompletePrinting(Document document) { }

        public void FailPrinting(Document document) { }
    }
}