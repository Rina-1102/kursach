using kursach.menus; // Использование пространства имен menus из проекта kursach

namespace kursach // Объявление пространства имен kursach
{
    internal class Program // Объявление внутреннего класса Program
    {
        private static void Main(string[] args) // Главный метод программы, точка входа
        {
            Service service = new Service(); // Создание экземпляра класса Service для управления логикой приложения
            MainMenu menu = new MainMenu(service); // Создание экземпляра главного меню, передача сервиса в конструктор
            menu.Draw(); // Вызов метода Draw для отображения главного меню и запуска взаимодействия с пользователем
        }
    }
}
