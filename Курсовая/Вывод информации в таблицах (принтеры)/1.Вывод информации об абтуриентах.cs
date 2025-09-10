// Пространство имен для принтеров в проекте kursach
namespace kursach.printers
{
    // Внутренний класс ApplicationPrinter, реализующий интерфейс IPrinter для коллекции заявлений
    internal class ApplicationPrinter : IPrinter<ICollection<Application>>
    {
        // Метод для вывода информации о коллекции заявлений
        public void Print(ICollection<Application> applications)
        {
            // Вывод заголовка таблицы с выравниванием
            Console.Write("#" + "\t| ");
            Console.Write("ID абитуриента:");
            // Установка позиции курсора для выравнивания столбца
            Console.CursorLeft += 15 - "ID абитуриента:".Length;
            Console.Write(" | " + "Специальность:");
            // Установка позиции курсора для выравнивания столбца
            Console.CursorLeft += 35 - "Специальность:".Length;
            Console.Write(" | " + "Дата подачи:");
            // Установка позиции курсора для выравнивания столбца
            Console.CursorLeft += 15 - "Дата подачи:".Length;
            Console.Write(" | " + "Баллы:");
            // Установка позиции курсора для выравнивания столбца
            Console.CursorLeft += 10 - "Баллы:".Length;
            Console.WriteLine(" | " + "Оригинал документов:");

            // Определение количества свободных мест
            int freePlaces;
            // Проверка наличия заявлений в коллекции
            if (applications.Any())
                // Получение количества свободных мест из первой заявки
                freePlaces = applications.ElementAt(0).applicationSpecialty.freePlaces;
            else
                // Если заявлений нет, устанавливаем 0 свободных мест
                freePlaces = 0;

            // Перебор всех заявлений в коллекции
            for (int i = 0; i < applications.Count(); i++)
            {
                // Получение текущей заявки
                var application = applications.ElementAt(i);

                // Вывод информации о заявке с форматированием
                Console.Write(application.applicationId + "\t| ");
                Console.Write(application.applicationStudent.studentID);
                // Выравнивание столбца с ID абитуриента
                Console.CursorLeft += 15 - application.applicationStudent.studentID.ToString().Length;
                Console.Write(" | " + application.applicationSpecialty.specialtyName);
                // Выравнивание столбца с названием специальности
                Console.CursorLeft += 35 - application.applicationSpecialty.specialtyName.ToString().Length;
                Console.Write(" | " + application.applicationSubmissionDate.ToShortDateString());
                // Выравнивание столбца с датой подачи
                Console.CursorLeft += 15 - application.applicationSubmissionDate.ToShortDateString().Length;
                Console.Write(" | " + application.applicationExamValue);
                // Выравнивание столбца с баллами
                Console.CursorLeft += 10 - application.applicationExamValue.ToString().Length;
                
                // Проверка, проходит ли абитуриент по баллам
                if (application.applicationExamValue < application.applicationSpecialty.minScore)
                    // Вывод сообщения о непрохождении
                    Console.WriteLine(" | " + "(Не проходит)");
                else
                    // Вывод информации об оригинале документов
                    Console.WriteLine(" | " + application.isOriginalDocumentSubmitted);
                
                // Проверка достижения лимита свободных мест
                if (i == freePlaces)
                {
                    // Установка курсора в позицию для вывода информации о занятых местах
                    Console.CursorLeft = 100;
                    Console.WriteLine("Занято " + i + " из " + freePlaces + " мест.");
                }
            }
        }
    }
}