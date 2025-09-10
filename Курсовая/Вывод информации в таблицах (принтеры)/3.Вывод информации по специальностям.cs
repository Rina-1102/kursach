// Пространство имен для принтеров в проекте kursach
namespace kursach.printers
{
    // Внутренний класс SpecialtyPrinter, реализующий интерфейс IPrinter для репозитория специальностей
    internal class SpecialtyPrinter : IPrinter<IRepository<Specialty>>
    {
        // Метод для вывода информации о специальностях из репозитория
        public void Print(IRepository<Specialty> specialties)
        {
            // Вывод заголовка таблицы с выравниванием
            Console.Write("#" + "\t| ");
            Console.Write("Специальность:");
            // Установка позиции курсора для выравнивания столбца (45 символов)
            Console.CursorLeft += 45 - "Специальность:".Length;
            Console.Write(" | " + "Кафедра:");
            // Установка позиции курсора для выравнивания столбца (30 символов)
            Console.CursorLeft += 30 - "Кафедра:".Length;
            Console.Write(" | " + "Мин.балл:");
            // Установка позиции курсора для выравнивания столбца (15 символов)
            Console.CursorLeft += 15 - "Мин.балл:".Length;
            Console.WriteLine(" | " + "Места:");

            // Перебор всех специальностей в репозитории
            for (int i = 0; i < specialties.Length; i++)
            {
                // Получение специальности по индексу
                var specialty = specialties.GetByIndex(i);
                
                // Вывод информации о специальности с форматированием
                Console.Write(specialty.specialtyId + "\t| ");
                Console.Write(specialty.specialtyName);
                // Выравнивание столбца с названием специальности
                Console.CursorLeft += 45 - specialty.specialtyName.Length;
                Console.Write(" | " + specialty.specialtyDepartment);
                // Выравнивание столбца с названием кафедры
                Console.CursorLeft += 30 - specialty.specialtyDepartment.Length;
                Console.Write(" | " + specialty.minScore);
                // Выравнивание столбца с минимальным баллом
                Console.CursorLeft += 15 - specialty.minScore.ToString().Length;
                // Вывод количества свободных мест и переход на новую строку
                Console.WriteLine(" | " + specialty.freePlaces);
            }
        }
    }
}