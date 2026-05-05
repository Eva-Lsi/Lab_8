// Класс Document выполняет двойную роль:
// 1) Он является контекстом паттерна «Состояние»: хранит ссылку на текущий объект-состояние
//    и делегирует ему вызовы (AddToQueue, Print, CompletePrinting, FailPrinting). Контекст не
//    должен проверять состояние; все переходы и реакции инкапсулированы в конкретных состояниях.
// 2) Он является конкретным коллегой в паттерне «Посредник»: взаимодействует с медиатором через состояния.
//    Коллега не знает о других коллегах и передаёт события посреднику.

namespace Lab8
{
    public class Document : Colleague
    {
        public string Title { get; }
        private IState _state;
        public IState State => _state;

        public Document(string title)
        {
            Title = title;
            _state = new NewState();
        }

        // Обеспечиваем доступ состояния к посреднику (передаётся через Context).
        internal IMediator MediatorAccessor => Mediator;

        // Метод контекста для смены состояния; вызывается конкретными состояниями.
        public void SetState(IState state)
        {
            _state = state;
        }

        // Делегирование поведения текущему состоянию. Контекст не знает, что делать,
        // он просто передаёт вызов объекту текущего состояния.
        public void AddToQueue()
        {
            _state.AddToQueue(this);
        }

        public void Print()
        {
            _state.Print(this);
        }

        public void CompletePrinting()
        {
            _state.CompletePrinting(this);
        }

        public void FailPrinting()
        {
            _state.FailPrinting(this);
        }
    }
}