// Пространство имен для логики приложения
namespace kursach
{
    // Класс Service представляет сервисный слой приложения
    public class Service
    {
        // Публичное свойство для репозитория студентов
        // IRepository<Student> - интерфейс для работы с данными студентов
        // studentRepository - экземпляр репозитория для управления студентами
        // Свойство только для чтения (get)
        // Инициализация свойства новым экземпляром StudentRepository
        public IRepository<Student> studentRepository { get; } = new StudentRepository();
    }
}