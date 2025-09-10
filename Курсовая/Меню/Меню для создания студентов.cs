using System.Globalization;
using System.Text.RegularExpressions;
using kursach.printers;

namespace kursach.menus
{
    internal class CreateStudentMenu
    {
        // Заголовок окна создания студента
        public string Title => "Добавление студента:";

        // Сервис для работы с данными и ссылка на предыдущее меню
        private Service data { get; }
        private IMenu previous { get; }
        
        // Принтер для текстового вывода
        IPrinter<string> textPrinter = new TextPrinter();
        
        // Переменные для хранения вводимых данных
        string input, name, passport, phone, email;

        // Конструктор - инициализация данных и ссылки на предыдущее меню
        public CreateStudentMenu(IMenu previous, Service data)
        {
            this.data = data;
            this.previous = previous;
        }

        // Основной метод отрисовки интерфейса и сбора данных
        private void Draw()
        {
            bool correct = false; // Флаг успешного завершения ввода
            
            // Цикл продолжается до тех пор, пока все данные не будут введены корректно
            do
            {
                try
                {
                    // Очистка экрана и вывод заголовка
                    Console.Clear();
                    textPrinter.Print(Title);
                    textPrinter.Line();

                    // === ВВОД И ПРОВЕРКА ФИО ===
                    // Запрос ввода ФИО с указанием формата
                    textPrinter.Print("Введите ФИО студента в формате: Фамилия Имя Отчество");
                    // Чтение ввода, удаление пробелов и приведение к правильному регистру
                    input = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim());
                    textPrinter.Break(2); // Отступ
                    // Валидация имени с помощью специального класса
                    new VerifyName().Verify(input);
                    name = input; // Сохранение корректного имени

                    // === ВВОД И ПРОВЕРКА ПАСПОРТА ===
                    textPrinter.Print("Введите номер паспорта студента в формате: \'0000 000000\'");
                    input = Console.ReadLine(); // Чтение номера паспорта
                    textPrinter.Break(2);
                    // Проверка корректности формата паспорта
                    new VerifyPassport().Verify(input);
                    passport = input;

                    // === ВВОД И ПРОВЕРКА ТЕЛЕФОНА ===
                    textPrinter.Print("Введите номер телефона студента в формате: \'+7 000 000 0000\'");
                    // Чтение и очистка номера от пробелов и дефисов
                    input = Regex.Replace(Console.ReadLine().Trim(), @"[\s-]", "");
                    textPrinter.Break(2);
                    // Валидация номера телефона
                    new VerifyPhone().Verify(input);
                    // Форматирование номера с пробелами для красивого отображения
                    phone = input.Insert(2, " ").Insert(6, " ").Insert(10, " ");

                    // === ВВОД И ПРОВЕРКА EMAIL ===
                    textPrinter.Print("Введите электронную почту студента в формате: \'emailaddress@example.com\'");
                    input = Console.ReadLine();
                    textPrinter.Break(2);
                    // Проверка корректности email адреса
                    new VerifyEmail().Verify(input);
                    email = input;

                    // Если все проверки пройдены успешно, выходим из цикла
                    correct = true;
                }
                catch (Exception) // Обработка любых ошибок валидации
                {
                    // Вывод сообщения об ошибке
                    textPrinter.Print("Неверные данные!");
                    // Предложение вариантов действий
					textPrinter.Print("[esc] - назад \t [enter] - повторить");
                    
                    // Обработка выбора пользователя
                    switch (Console.ReadKey().Key)
                    {
                        case ConsoleKey.Escape: // Возврат в предыдущее меню
                            Back();
                            break;

                        default: // Любая другая клавиша - повторение ввода
                            break;
                    }
                }

            } while (!correct); // Повторять пока не будет корректного ввода
        }

        // Публичный метод для создания студента
        public void Create()
        {
            Draw(); // Сначала собираем данные через интерфейс
            // Создание и добавление нового студента в репозиторий
            data.studentRepository.Add(new Student(data.studentRepository.Length, passport, name, phone, email));
        }

        // Возврат к предыдущему меню
        private void Back()
        {
            previous.Draw(); // Перерисовываем предыдущее меню
        }
    }
}