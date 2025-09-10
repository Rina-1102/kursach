// Пространство имен для принтеров в проекте kursach
namespace kursach.printers
{
    // Внутренний класс StudentPrinter, реализующий интерфейс IPrinter для репозитория студентов
    internal class StudentPrinter : IPrinter<IRepository<Student>>
    {
        // Метод для вывода информации о студентах из репозитория
        public void Print(IRepository<Student> students)
        {
            // Вывод заголовка таблицы с выравниванием
            Console.Write("#" + "\t| ");
            Console.Write("ФИО:");
            // Установка позиции курсора для выравнивания столбца ФИО (30 символов)
            Console.CursorLeft += 30 - "ФИО:".Length;
            Console.Write(" | " + "Телефон:");
            // Установка позиции курсора для выравнивания столбца телефона (20 символов)
            Console.CursorLeft += 20 - "Телефон:".Length;
            Console.WriteLine(" | " + "Почта:");

            // Перебор всех студентов в репозитории
            for (int i = 0; i < students.Length; i++)
            {
                // Получение студента по индексу
                var student = students.GetByIndex(i);
                
                // Вывод ID студента с табуляцией
                Console.Write(student.studentID + "\t| ");
                // Вывод ФИО студента
                Console.Write(student.studentName);
                // Выравнивание столбца с ФИО (30 символов)
                Console.CursorLeft += 30 - student.studentName.Length;
                // Вывод телефона студента
                Console.Write(" | " + student.studentPhone);
                // Выравнивание столбца с телефоном (20 символов)
                Console.CursorLeft += 20 - student.studentPhone.Length;
                // Вывод email студента и переход на новую строку
                Console.WriteLine(" | " + student.studentEmail);
            }
        }
    }
}