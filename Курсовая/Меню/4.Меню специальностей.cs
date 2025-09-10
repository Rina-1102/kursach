using kursach.printers;  // Пространство имен для принтеров вывода

namespace kursach.menus  // Пространство имен для меню
{
    internal class SpecialtyMenu : IMenu  // Меню работы со специальностями
    {
        // Заголовок меню специальностей
        public string Title => "Направления в системе:";
        
        // Подсказки по управлению в меню
        public string Controls => "[1] - Посмотреть заявления \t [esc] Назад";
        
        // Ссылка на предыдущее меню для навигации
        public IMenu Previous { get; private set; }

        // Сервис данных приложения
        Service data { get; }
        
        // Индекс выбранной специальности в списке
        int selected = 0;
        
        // Режим выбора (true - выбор для дальнейших действий, false - просмотр)
        bool choiceMode = false;

        // Конструктор меню специальностей
        public SpecialtyMenu(IMenu previous, Service data, bool choiceMode = false)
        {
            Previous = previous;      // Сохранение ссылки на предыдущее меню
            this.data = data;         // Сохранение сервиса данных
            this.choiceMode = choiceMode;  // Установка режима работы
        }

        // Принтеры для вывода текста и таблиц
        IPrinter<string> textPrinter = new TextPrinter();
        IPrinter<IRepository<Specialty>> tablePrinter = new SpecialtyPrinter();
        
        // Метод отрисовки меню
        public void Draw()
        {
            Console.Clear();  // Очистка консоли
            textPrinter.Print(Title);  // Вывод заголовка меню
            tablePrinter.Line();  // Разделительная линия для таблицы
            tablePrinter.Print(data.specialtyRepository);  // Вывод таблицы специальностей
            tablePrinter.Break(2);  // Пропуск 2 строк после таблицы
            textPrinter.Print(Controls);  // Вывод управляющих подсказок

            GetInput();  // Запуск обработки пользовательского ввода
        }

        // Метод обработки пользовательского ввода
        public void GetInput()
        {
            bool exit = false;  // Флаг для выхода из цикла
            while (!exit)
            {
                Console.CursorTop = selected + 4;  // Установка курсора на выбранную строку
                
                // Обработка нажатых клавиш
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.Escape:  // Возврат в предыдущее меню
                        Back();
                        break;
                        
                    case ConsoleKey.Enter:  // Выбор специальности (Enter или 1)
                    case ConsoleKey.D1:
                        if (!choiceMode)  // Если режим просмотра
                            // Открытие меню заявлений для выбранной специальности
                            new ApplicationMenu(this, data.specialtyRepository.GetByIndex(selected), data).Draw();
                        else  // Если режим выбора
                        {
                            data.selectedAnswer = selected;  // Сохранение выбранного индекса
                            exit = true;  // Выход из цикла
                        }
                        break;
                        
                    case ConsoleKey.UpArrow:  // Навигация вверх по списку
                        if (selected > 0)
                        {
                            selected--;  // Уменьшение индекса выбранного элемента
                        }
                        break;
                        
                    case ConsoleKey.DownArrow:  // Навигация вниз по списку
                        if (selected < data.specialtyRepository.Length - 1)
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
        public void Back()
        {
            Previous.Draw();  // Отрисовка предыдущего меню
        }
    }
}