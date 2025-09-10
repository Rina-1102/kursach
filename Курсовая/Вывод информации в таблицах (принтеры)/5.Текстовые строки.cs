// Пространство имен для принтеров в проекте kursach
namespace kursach.printers
{
    // Внутренний класс TextPrinter, реализующий интерфейс IPrinter для строк
    internal class TextPrinter : IPrinter<string>
    {
        // Метод для вывода текстовой строки
        public void Print(string text)
        {
            // Вывод переданного текста в консоль с переносом строки
            Console.WriteLine(text);
        }
    }
}