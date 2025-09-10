// Импорт пространства имен для работы с регулярными выражениями
using System.Text.RegularExpressions;

// Объявление пространства имен для проекта
namespace kursach
{
    // Объявление внутреннего интерфейса IVerify
    internal interface IVerify
    {
        // Объявление метода Verify для проверки данных
        public void Verify(string data);

        // Статический метод ValidateMask для проверки строки по маске
        // Возвращает true если строка не пустая и соответствует регулярному выражению
        public static bool ValidateMask(string input, string mask) => 
            // Проверка что строка не null, не пустая и не состоит из пробелов
            (!string.IsNullOrWhiteSpace(input) && 
             // Проверка соответствия строки регулярному выражению
             Regex.IsMatch(input, mask));
    }
}