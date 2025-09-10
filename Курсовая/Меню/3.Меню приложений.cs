using kursach.printers;  

namespace kursach.menus  
{
    internal class ApplicationMenu : IMenu
    {
        // Заголовок меню с названием специальности
        public string Title => "Заявления по специальности: " + specialty.specialtyName;

        // Управляющие клавиши меню
        public string Controls => "[1] - Добавить заявление\t[2] - Удалить заявление\t[3] - Обновить\t[4] - Подать оригинал \t [esc] - Назад";

        // Принтеры для вывода текста и таблиц
        IPrinter<string> textPrinter = new TextPrinter();
        IPrinter<ICollection<Application>> tablePrinter = new ApplicationPrinter();
        
        // Ссылка на предыдущее меню
        public IMenu Previous { get; set; }
        
        // Сервис данных и специальность
        private Service data { get; set; }
        private Specialty specialty { get; set; }
        
        // Переменные для навигации
        private int selected = 0;  // Выбранный элемент
        private int max = 0;       // Максимальное количество элементов
        private ICollection<Application> table;  // Коллекция заявлений

        // Конструктор меню
        public ApplicationMenu(IMenu previous, Specialty specialty, Service data)
        {
            Previous = previous;
            this.data = data;
            this.specialty = specialty;
        }

        // Метод отрисовки меню
        public void Draw()
        {
            Console.Clear();
            textPrinter.Print(Title);  // Вывод заголовка
            textPrinter.Line();        // Разделительная линия
            
            // Получение списка заявлений для специальности
            table = data.admission.CreateApplicationList(specialty);
            max = table.Count();  // Обновление максимального количества
            
            tablePrinter.Print(table);  // Вывод таблицы заявлений
            tablePrinter.Break(3);      // Пропуск строк
            
            textPrinter.Print(Controls);  // Вывод управляющих клавиш
            GetInput();                   // Обработка ввода
        }

        // Метод обработки пользовательского ввода
        public void GetInput()
        {
            while (true)
            {
                Console.CursorTop = selected + 4;  // Установка позиции курсора
                
                switch (Console.ReadKey(true).Key)  // Чтение нажатой клавиши
                {
                    case ConsoleKey.Escape:  // Возврат назад
                        Back();
                        break;
                        
                    case ConsoleKey.D1:  // Добавление заявления
                        new StudentMenu(this, data, true).Draw();
                        data.admission.CreateApplication(
                            data.studentRepository.GetByIndex(data.selectedAnswer), 
                            specialty);
                        Draw();
                        break;
                        
                    case ConsoleKey.D2:  // Удаление заявления (исправлено OR на отдельные case)
                    case ConsoleKey.Delete:
                        if (table.Any())  // Проверка на пустую таблицу
                        {
                            data.admission.RemoveApplication(
                                data.applicationRepository.GetById(table.ElementAt(selected).applicationId));
                            if (selected == max - 1)  // Исправлено условие
                                selected--;
                            Draw();
                        }
                        break;
                        
                    case ConsoleKey.D3:  // Обновление данных
                        new UpdateApplicationDB().UpdateTable(data.applicationRepository);
						Draw();
                        break;
                        
                    case ConsoleKey.D4:  // Подача оригинала документа (исправлено OR на отдельные case)
                    case ConsoleKey.Enter:
                        if (table.Any())  // Проверка на пустую таблицу
                        {
                            var application = data.applicationRepository.GetById(
                                table.ElementAt(selected).applicationId);
                            
                            if (application.isOriginalDocumentSubmitted)
                                application.isOriginalDocumentSubmitted = false;
                            else
                                application.SubmitOriginalDocument();
                            Draw();
                        }
                        break;
                        
                    case ConsoleKey.UpArrow:  // Навигация вверх
                        if (selected > 0)
                        {
                            selected--;
                        }
                        break;
                        
                    case ConsoleKey.DownArrow:  // Навигация вниз
                        if (selected < max - 1)
                        {
                            selected++;
                        }
                        break;
                        
                    default:
                        break;  // Игнорирование других клавиш
                }
            }
        }

        // Метод возврата к предыдущему меню
        private void Back()
        {
            Previous.Draw();
        }
    }
}