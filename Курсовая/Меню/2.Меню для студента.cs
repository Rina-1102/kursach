using kursach.printers;  // Подключение пространства имен для принтеров

namespace kursach.menus  // Пространство имен для меню приложения
{
    internal class StudentApplicationMenu : IMenu  // Меню заявлений конкретного студента
    {
        // Заголовок меню с именем студента
        public string Title => "Заявки студента " + student.studentName;
        
        // Подсказки по управлению в меню
        public string Controls => "[1] - Добавить заявление\t[2] - Удалить заявление\t[3] - Обновить\t[4] - Подать оригинал \t [esc] - Назад";
        
        // Ссылка на предыдущее меню
        public IMenu Previous { get; }

        // Студент, для которого отображаются заявления
        private Student student { get; }
        
        // Сервис данных приложения
        private Service data { get; }
        
        // Индекс выбранного заявления в списке
        int selected = 0;
        
        // Общее количество заявлений
        int max = 0;
        
        // Коллекция заявлений студента
        ICollection<Application> table;

        // Конструктор меню заявлений студента
        public StudentApplicationMenu(IMenu previous, Student student, Service data)
        {
            this.student = student;  // Сохранение объекта студента
            Previous = previous;     // Сохранение ссылки на предыдущее меню
            this.data = data;        // Сохранение сервиса данных
        }

        // Принтеры для вывода текста и таблиц
        IPrinter<string> textPrinter = new TextPrinter();
        IPrinter<ICollection<Application>> tablePrinter = new ApplicationPrinter();
        
        // Метод отрисовки меню
        public void Draw()
        {
            Console.Clear();  // Очистка консоли
            textPrinter.Print(Title);  // Вывод заголовка с именем студента
            textPrinter.Line();  // Разделительная линия
            
            // Получение списка заявлений студента
            table = data.admission.CreateApplicationList(student);
            max = table.Count();  // Сохранение количества заявлений
            
            tablePrinter.Print(table);  // Вывод таблицы с заявлениями
            textPrinter.Break(2);  // Пропуск 2 строк
            textPrinter.Print(Controls);  // Вывод управляющих подсказок

            GetInput();  // Запуск обработки пользовательского ввода
        }

        // Метод обработки пользовательского ввода
        public void GetInput()
        {
            while (true)  // Бесконечный цикл обработки ввода
            {
                Console.CursorTop = selected + 4;  // Установка позиции курсора для выделения
                
                // Обработка нажатых клавиш
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.Escape:  // Возврат в предыдущее меню
                        Back();
                        break;
                        
                    case ConsoleKey.D1:  // Добавление нового заявления
                        new SpecialtyMenu(this, data, true).Draw();  // Меню выбора специальности
                        // Создание заявления для выбранной специальности
                        data.admission.CreateApplication(student, data.specialtyRepository.GetByIndex(data.selectedAnswer));
                        Draw();  // Перерисовка меню
                        break;
                        
                    case ConsoleKey.D2:  // Удаление заявления (исправлено OR на отдельные case)
                    case ConsoleKey.Delete:
                        // Удаление выбранного заявления по ID
                        data.admission.RemoveApplication(data.applicationRepository.GetById(table.ElementAt(selected).applicationId));
                        if (selected == max - 1)  // Исправлено: проверка на последний элемент
						selected--;  // Корректировка индекса при удалении последнего элемента
                        Draw();  // Перерисовка меню
                        break;
                        
                    case ConsoleKey.D3:  // Обновление данных заявлений
                        new UpdateApplicationDB().UpdateTable(data.applicationRepository);
                        Draw();  // Перерисовка меню
                        break;
                        
                    case ConsoleKey.D4:  // Подача оригинала документов (исправлено OR на отдельные case)
                    case ConsoleKey.Enter:
                        var application = data.applicationRepository.GetById(table.ElementAt(selected).applicationId);
                        if (application.isOriginalDocumentSubmitted)
                            application.isOriginalDocumentSubmitted = false;  // Отзыв оригинала
                        else
                            application.SubmitOriginalDocument();  // Подача оригинала
                        Draw();  // Перерисовка меню
                        break;
                        
                    case ConsoleKey.UpArrow:  // Навигация вверх по списку
                        if (selected > 0)
                        {
                            selected--;  // Уменьшение индекса выбранного элемента
                        }
                        break;
                        
                    case ConsoleKey.DownArrow:  // Навигация вниз по списку
                        if (selected < max - 1)
                        {
                            selected++;  // Увеличение индекса выбранного элемента
                        }
                        break;
                        
                    default:  // Игнорирование других клавиш
                        break;
                }
            }
        }

        // Метод возврата к предыдущему меню
        private void Back()
        {
            Previous.Draw();  // Отрисовка предыдущего меню
        }
    }
}