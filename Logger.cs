// Логгер — ещё один коллега. Он получает сообщения от посредника и выводит их.
// Логгер не знает о других коллегах и просто записывает события в консоль.

namespace Lab8
{
    public class Logger : Colleague
    {
        public void WriteMessage(string message)
        {
            Console.WriteLine($"[Лог] {message}");
        }
    }
}