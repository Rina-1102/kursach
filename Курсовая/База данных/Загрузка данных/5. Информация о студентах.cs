using System.Data.SqlClient; // Импорт пространства имен для работы с SQL Server

namespace kursach 
{
    // Класс для загрузки студентов из базы данных
    // Реализует интерфейс ILoad для работы с объектами Student и репозиторием IRepository<Student>
    internal class LoadStudents : ILoad<Student, IRepository<Student>>
    {
        private Database database = new Database(); // Создание экземпляра класса для работы с базой данных
        
        // Метод для загрузки всех студентов в репозиторий
        public void LoadAll(IRepository<Student> repository)
        {
            using (SqlConnection connection = database.getConnection()) // Получение и использование соединения с базой данных
            {
                connection.Open(); // Открытие соединения с базой данных
                using (SqlCommand command = new SqlCommand("select * from Students", connection)) // Создание SQL-команды для выборки всех студентов
                {
                    using (SqlDataReader reader = command.ExecuteReader()) // Выполнение команды и получение reader'а для чтения данных
                    {
                        while (reader.Read()) // Чтение данных построчно
                        {
                            repository.Add(LoadSingle(reader, connection)); // Загрузка одиночного студента и добавление в репозиторий
                        }
                    }
                }
            }
        }

        // Метод для создания объекта Student из данных reader'а
        public Student LoadSingle(SqlDataReader reader, SqlConnection connection)
        {
            int studentId = reader.GetInt32(0); // Получение ID студента из первого столбца
            string firstName = reader.GetString(1); // Получение имени студента из второго столбца
            string lastName = reader.GetString(2); // Получение фамилии студента из третьего столбца
            string patronymic = reader.GetString(3); // Получение отчества студента из четвертого столбца
            string phone = reader.GetString(4); // Получение телефона студента из пятого столбца

            // Создание объекта студента с полученными данными
            Student student = new Student(studentId, firstName, lastName, patronymic, phone);

            // Загрузка экзаменов для данного студента
            ILoad<Exam, Student> loadExams = new LoadExams(); // Создание экземпляра класса для загрузки экзаменов
            loadExams.LoadAll(student); // Загрузка всех экзаменов студента

            return student; // Возврат созданного объекта студента
        }
    }
}