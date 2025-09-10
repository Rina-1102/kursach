using System.Data.SqlClient; // Импорт пространства имен для работы с SQL Server

namespace kursach 
{
    // Класс для загрузки экзаменов из базы данных
    // Реализует интерфейс ILoad для работы с объектами Exam и Student
    internal class LoadExams : ILoad<Exam, Student>
    {
        private Database database = new Database(); // Создание экземпляра класса для работы с базой данных
        
        // Метод для загрузки всех экзаменов для конкретного студента
        public void LoadAll(Student student)
        {
            using (SqlConnection connection = database.getConnection()) // Получение и использование соединения с базой данных
            {
                connection.Open(); // Открытие соединения с базой данных
                using (SqlCommand command = new SqlCommand( // Создание SQL-команды для выборки экзаменов студента
                    "select e.id, e.name, score, date from ExamScores s " + // Выборка ID экзамена, названия, балла и даты
                    "join Exams e on s.examID = e.id " + // JOIN с таблицей Exams для получения названия экзамена
                    "join Students st on s.studentID = st.id " + // JOIN с таблицей Students для связи со студентом
                    "where st.passport = @passport", // Условие выборки по паспорту студента
                    connection))
                {
                    command.Parameters.AddWithValue("@passport", student.studentPassport); // Добавление параметра с паспортом студента
                    using (SqlDataReader reader = command.ExecuteReader()) // Выполнение команды и получение reader'а для чтения данных
                    {
                        while (reader.Read()) // Чтение данных построчно
                        {
                            student.AddExam(LoadSingle(reader, connection)); // Загрузка одиночного экзамена и добавление студенту
                        }
                    }
                }
            }
        }

        // Метод для создания объекта Exam из данных reader'а
        public Exam LoadSingle(SqlDataReader reader, SqlConnection connection)
        {
            // Создание и возврат объекта Exam с данными из reader'а
            return new Exam(
                reader.GetInt32(0), // Получение ID экзамена из первого столбца
                reader.GetString(1), // Получение названия экзамена из второго столбца
                reader.GetInt32(2), // Получение балла за экзамен из третьего столбца
                reader.GetDateTime(3) // Получение даты экзамена из четвертого столбца
            );
        }
    }
}