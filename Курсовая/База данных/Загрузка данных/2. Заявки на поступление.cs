using System.Data.SqlClient; // Импорт пространства имен для работы с SQL Server

namespace kursach 
{
    // Класс для загрузки заявок из базы данных
    // Реализует интерфейс ILoad для работы с объектами Application и репозиторием IRepository<Application>
    internal class LoadApplications : ILoad<Application, IRepository<Application>>
    {
        Database database = new Database(); // Создание экземпляра класса для работы с базой данных
        private IRepository<Student> students; // Репозиторий для работы со студентами
        private IRepository<Specialty> specialties; // Репозиторий для работы со специальностями

        // Конструктор класса, принимающий репозитории студентов и специальностей
        public LoadApplications(IRepository<Student> studentRepository, IRepository<Specialty> specialtyRepository)
        {
            students = studentRepository; // Инициализация репозитория студентов
            specialties = specialtyRepository; // Инициализация репозитория специальностей
        }

        // Метод для загрузки всех заявок в репозиторий
        public void LoadAll(IRepository<Application> repository)
        {
            using (SqlConnection connection = database.getConnection()) // Получение и использование соединения с базой данных
            {
                connection.Open(); // Открытие соединения с базой данных
                using (SqlCommand command = new SqlCommand("select studentId, specialtyId, submissionDate, originalDocumentSubmitted from Applications", connection)) // Создание SQL-команды для выборки всех заявок
                {
                    using (SqlDataReader reader = command.ExecuteReader()) // Выполнение команды и получение reader'а для чтения данных
                    {
                        while (reader.Read()) // Чтение данных построчно
                        {
                            repository.Add(LoadSingle(reader, connection)); // Загрузка одиночной заявки и добавление в репозиторий
                        }
                    }
                }
            }
        }

        // Метод для создания объекта Application из данных reader'а
        public Application LoadSingle(SqlDataReader reader, SqlConnection connection)
        {
            int studentId = reader.GetInt32(0); // Получение ID студента из первого столбца
            int specialtyId = reader.GetInt32(1); // Получение ID специальности из второго столбца
            DateTime applicationDate = reader.GetDateTime(2); // Получение даты подачи заявки из третьего столбца
            bool isAccepted = reader.GetBoolean(3); // Получение статуса принятия оригиналов документов из четвертого столбца

            Student student = students.GetById(studentId); // Получение объекта студента по ID
            Specialty specialty = specialties.GetById(specialtyId); // Получение объекта специальности по ID

            Application application = new Application(student, specialty, applicationDate, isAccepted); // Создание объекта заявки
            application.applicationStudent.applications.Add(application); // Добавление заявки в коллекцию заявок студента

            return application; // Возврат созданного объекта заявки
        }
    }
}