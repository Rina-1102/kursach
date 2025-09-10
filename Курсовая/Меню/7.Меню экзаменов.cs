using kursach.printers;

namespace kursach.menus
{
    internal class ExamMenu : IMenu
    {
        // Заголовок меню экзаменов
        public string Title => "Экзамены:";

        // Подсказки по управлению в меню
        public string Controls => "[enter] - выбрать \t [esc] - назад";

        // Ссылка на предыдущее меню для навигации назад
        public IMenu Previous { get; }

        // Студент, для которого добавляются экзамены
        Student Student { get; }
        
        // Сервис данных для работы с репозиториями
        Service data { get; }
        
        // Индекс выбранного экзамена в списке
        int selected = 0;
        
        // Коллекция уникальных названий экзаменов
        IEnumerable<string> exams { get; set; }
        
        // Принтер для текстового вывода
        IPrinter<string> textPrinter = new TextPrinter();

        // Конструктор инициализирует меню с данными студента и сервиса
        public ExamMenu(IMenu previous, Student student, Service data)
        {
            Previous = previous;
            Student = student;
            this.data = data;
            // Получение всех уникальных названий экзаменов из базы данных
            exams = data.studentRepository.GetAll().SelectMany(x => x.exams).Select(x => x.examName).Distinct();
        }

        // Метод отрисовки интерфейса меню
        public void Draw()
        {
            Console.Clear(); // Очистка консоли
            textPrinter.Print(Title); // Вывод заголовка меню
            textPrinter.Line(); // Разделительная линия

            // Проверка наличия экзаменов в базе данных
            if (!exams.Any())
            {
                textPrinter.Print("Нет доступных экзаменов в базе данных");
                textPrinter.Break(2);
                textPrinter.Print("Нажмите любую клавишу для возврата...");
                Console.ReadKey();
                Back();
                return;
            }

            // Вывод списка всех доступных экзаменов
            int index = 0;
            foreach (var exam in exams)
            {
                // Подсветка выбранного элемента
                if (index == selected)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("> " + exam);
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("  " + exam);
                }
                index++;
            }
            
            textPrinter.Break(5); // Отступ после списка
            textPrinter.Print(Controls); // Вывод управляющих подсказок
            GetInput(); // Запуск обработки пользовательского ввода
        }

        // Метод обработки пользовательского ввода
        public void GetInput()
        {
            bool exit = false; // Флаг для выхода из цикла ввода
            
            while (!exit)
            {
                Console.CursorTop = selected + 3; // Установка курсора на выбранный элемент
                
                // Обработка нажатых клавиш
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.Escape: // Возврат в предыдущее меню
                        Back();
                        exit = true;
                        break;
                        
                    case ConsoleKey.Enter: // Выбор экзамена
                        // Проверка, не добавлен ли уже этот экзамен студенту
                        string selectedExamName = exams.ElementAt(selected);
                        if (Student.exams.FirstOrDefault(x => x.examName == selectedExamName) == null)
                        {
                            Console.CursorTop = exams.Count() + 4;
                            textPrinter.Print("Введите количество полученных баллов (0-100):");
							try
                            {
                                string score = Console.ReadLine();
                                // Валидация введенных баллов
                                new VerifyExamScore().Verify(score);
                                int scoreValue = Convert.ToInt32(score);
                                
                                // Создание и добавление нового экзамена
                                Student.exams.Add(new Exam(Student.exams.Count + 1, selectedExamName, scoreValue, DateTime.Now));
                                
                                // Подтверждение успешного добавления
                                Console.Clear();
                                textPrinter.Print($"Экзамен '{selectedExamName}' успешно добавлен с баллом: {scoreValue}");
                                textPrinter.Break(2);
                                textPrinter.Print("Нажмите любую клавишу для продолжения...");
                                Console.ReadKey();
                                exit = true;
                                Back(); // Возврат в предыдущее меню
                            }
                            catch (Exception) // Обработка ошибок ввода
                            {
                                Console.Clear();
                                textPrinter.Print("Неверные данные! Баллы должны быть числом от 0 до 100");
                                textPrinter.Break(2);
                                textPrinter.Print("Нажмите любую клавишу для продолжения...");
                                Console.ReadKey();
                                Draw(); // Перерисовка меню
                            }
                        }
                        else // Если экзамен уже добавлен
                        {
                            Console.Clear();
                            textPrinter.Print("Эти данные уже есть в базе");
                            textPrinter.Break(2);
                            textPrinter.Print("Нажмите любую клавишу для продолжения...");
                            Console.ReadKey();
                            Draw(); // Перерисовка меню
                        }
                        break;
                        
                    case ConsoleKey.UpArrow: // Навигация вверх по списку
                        if (selected > 0)
                        {
                            selected--;
                            Draw(); // Обновление отображения
                        }
                        break;
                        
                    case ConsoleKey.DownArrow: // Навигация вниз по списку
                        if (selected < exams.Count() - 1)
                        {
                            selected++;
                            Draw(); // Обновление отображения
                        }
                        break;
                        
                    default: // Игнорирование других клавиш
                        break;
                }
            }
        }
        
        // Метод возврата к предыдущему меню
        public void Back()
        {
            Previous.Draw(); // Отрисовка предыдущего меню
        }
    }
}