// Пространство имен проекта
namespace kursach
{
    // Класс репозитория для работы с заявлениями о приеме
    // Реализует интерфейс IRepository для типа Application
    public class ApplicationRepository : IRepository<Application>
    {
        // Внутренняя коллекция для хранения всех заявлений
        private ICollection<Application> _applications = new List<Application>();

        // Свойство, возвращающее текущее количество заявлений в репозитории
        public int Length { get; private set; } = 0;

        // Метод для получения всех заявлений из репозитория
        public ICollection<Application> GetAll() => _applications;

        // Метод для поиска заявления по уникальному идентификатору
        // Возвращает null если заявление с указанным ID не найдено
        public Application GetById(int id) => _applications.FirstOrDefault(a => a.applicationId == id);

        // Метод для получения заявления по его индексу в коллекции
        // Используется для прямого доступа по порядковому номеру
        public Application GetByIndex(int index) => _applications.ElementAt(index);

        // Метод для добавления нового заявления в репозиторий
        public void Add(Application application)
        {
            // Добавление заявления в коллекцию
            _applications.Add(application);
            // Установка ID заявления на основе общего количества заявлений
            application.applicationId = _applications.Count;
            // Обновление счетчика длины репозитория
            Length = _applications.Count;
        }

        // Метод для проверки наличия экзаменов у студента в заявлении
        // В текущей реализации только проверяет наличие данных об экзаменах
        public void CheckExams(Application application)
        {
            // Проверка, что у студента есть информация об экзаменах
            if (application.applicationStudent.exams != null)
            {
                // Место для добавления логики проверки и валидации экзаменов
                // Например: проверка минимальных баллов, соответствие специальности и т.д.
            }
        }

        // Метод для обновления данных существующего заявления
        public void Update(Application application)
        {
            // Поиск существующего заявления по ID
            var existingApplication = GetById(application.applicationId);
            // Если заявление найдено, обновляем его данные
            if (existingApplication != null)
            {
                // Обновление информации о студенте
                existingApplication.applicationStudent = application.applicationStudent;
                // Обновление выбранной специальности
                existingApplication.applicationSpecialty = application.applicationSpecialty;
                // Обновление даты подачи заявления
                existingApplication.applicationSubmissionDate = application.applicationSubmissionDate;
                // Обновление статуса подачи оригиналов документов
                existingApplication.isOriginalDocumentSubmitted = application.isOriginalDocumentSubmitted;
            }
        }

        // Метод для удаления заявления по идентификатору
        public void Delete(int id)
        {
            // Поиск заявления по ID и удаление его из коллекции
            var applicationToRemove = GetById(id);
            if (applicationToRemove != null)
            {
                _applications.Remove(applicationToRemove);
                // Обновление счетчика длины после удаления
                Length = _applications.Count;
            }
        }
    }
}