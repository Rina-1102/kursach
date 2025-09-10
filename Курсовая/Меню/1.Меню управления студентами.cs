// Импорт пространств имен для работы с принтерами
using kursach.printers;

// Объявление пространства имен для меню
namespace kursach.menus
{
    // Внутренний класс меню студентов, реализующий интерфейс IMenu
    internal class StudentMenu : IMenu
    {
        // Заголовок меню
        public string Title => "Студенты в системе:";

        // Управляющие клавиши и их описание
        public string Controls => "[1] - Посмотреть заявления \t [2] - Добавить студента \t [3] - Добавить экзамен \n[4] - Удалить \t [5] - Обновить \t [Escape] - Назад";

        // Принтер для текстовых данных
        IPrinter<string> textPrinter = new TextPrinter();
        // Принтер для табличных данных студентов
        IPrinter<IRepository<Student>> tablePrinter = new StudentPrinter();

        // Ссылка на предыдущее меню
        public IMenu Previous { get; private set; }
        // Сервис для работы с данными
        private Service data;
        // Индекс выбранного студента
        int selected = 0;
        // Режим выбора (true - только выбор, false - полное управление)
        bool choiceMode = false;

        // Конструктор меню студентов
        public StudentMenu(IMenu _previous, Service data, bool choiceMode = false)
        {
            Previous = _previous;
            this.data = data;
            this.choiceMode = choiceMode;
        }

        // Метод отрисовки меню
        public void Draw()
        {
            Console.Clear();
            textPrinter.Print(Title); // Печать заголовка
            tablePrinter.Line(); // Разделительная линия
            tablePrinter.Print(data.studentRepository); // Печать таблицы студентов
            tablePrinter.Break(2); // Двойной перенос строки
            textPrinter.Print(Controls); // Печать управляющих клавиш

            GetInput(); // Переход к обработке ввода
        }

        // Метод обработки пользовательского ввода
        public void GetInput()
        {
            bool exit = false;
            while (!exit)
            {
                Console.CursorTop = selected + 4; // Установка позиции курсора
                switch (Console.ReadKey(true).Key) // Обработка нажатия клавиш
                {
                    case ConsoleKey.Escape:
                        Back(); // Возврат назад
                        break;
                    case ConsoleKey.D1 or ConsoleKey.Enter:
                        if (!choiceMode)
                            // Переход к меню заявлений студента
                            new StudentApplicationMenu(this, data.studentRepository.GetByIndex(selected), data).Draw();
                        else
                        {
                            // В режиме выбора - сохранение выбранного индекса
                            data.selectedAnswer = selected;
                            exit = true;
                        }
                        break;
                    case ConsoleKey.D2:
                        if (!choiceMode)
                        {
                            // Создание нового студента
                            new CreateStudentMenu(this, data).Create();
                            Draw(); // Перерисовка меню
                        }
                        break;
                    case ConsoleKey.D3:
                        if (!choiceMode)
                        {
                            // Переход к меню экзаменов
                            new ExamMenu(this, data.studentRepository.GetByIndex(selected), data).Draw();
                            Draw(); // Перерисовка меню
                        }
                        break;
                    case ConsoleKey.D4 or ConsoleKey.Delete:
                        if (!choiceMode)
                        {
                            Console.Clear();
                            // Запрос подтверждения удаления
							textPrinter.Print("\tВы уверены? \n\n [1] - да \t [2] - нет");
                            switch (Console.ReadKey(true).Key)
                            {
                                case ConsoleKey.D1:
                                    // Удаление студента
                                    UpdateStudentDB update = new UpdateStudentDB();
                                    update.DeleteRow(data.studentRepository.GetByIndex(selected), data.studentRepository, data.applicationRepository);
                                    // Корректировка индекса выбора
                                    if (selected == data.studentRepository.Length)
                                    {
                                        selected--;
                                    }
                                    Draw(); // Перерисовка меню
                                    break;
                                case ConsoleKey.D2:
                                    Draw(); // Перерисовка меню без изменений
                                    break;
                            }
                        }
                        break;
                    case ConsoleKey.D5:
                        if (!choiceMode)
                        {
                            // Обновление таблицы студентов
                            new UpdateStudentDB().UpdateTable(data.studentRepository);
                            Draw(); // Перерисовка меню
                        }
                        break;
                    case ConsoleKey.UpArrow:
                        // Перемещение выбора вверх
                        if (selected > 0)
                        {
                            selected--;
                        }
                        break;
                    case ConsoleKey.DownArrow:
                        // Перемещение выбора вниз
                        if (selected < data.studentRepository.Length - 1)
                        {
                            selected++;
                        }
                        break;
                    default:
                        break;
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
							