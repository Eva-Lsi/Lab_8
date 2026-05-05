// Базовый класс для всех коллег. Коллеги знают о посреднике, но не знают друг о друге:
// это обеспечивает слабую связанность и позволяет изменять взаимодействие через посредника.
// Каждая конкретная коллега получает ссылку на посредника через метод SetMediator.
namespace Lab8
{
    public abstract class Colleague
    {
        protected IMediator Mediator;

        public void SetMediator(IMediator mediator)
        {
            Mediator = mediator;
        }
    }
}