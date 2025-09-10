using System.Data.SqlClient;
using System.Data;

namespace kursach
{
    // Класс для обновления данных экзаменов в базе данных
    public class UpdateExamDB : IUpdateDB<Student, Exam>
    {
        // Приватное поле для хранения ID студента
        private int studentID;
        
        // Метод для обновления таблицы экзаменационных оценок для конкретного студента
        public void UpdateTable(Student student)
        {
            // Сохранение ID студента для использования в других методах
            studentID = student.studentID;
            // Создание экземпляра класса для работы с базой данных
            Database db = new Database();
            // SQL-запрос для удаления всех записей экзаменов конкретного студента
            var sql = "delete from ExamScores where studentID = @id";
            
            // Использование подключения к базе данных
            using (var connection = db.getConnection())
            {
                // Создание команды SQL с использованием подключения
                using (var command = new SqlCommand(sql, connection))
                {
                    // Добавление параметра ID студента в команду
                    command.Parameters.Add("@id", SqlDbType.Int).Value = studentID;

                    // Открытие подключения к базе данных
                    connection.Open();
                    // Выполнение команды удаления записей
                    command.ExecuteNonQuery();
                    // Закрытие подключения к базе данных
                    connection.Close();

                    // Цикл для обновления каждого экзамена студента
                    for (int i = 0; i < student.exams.Count; i++)
                    {
                        // Вызов метода UpdateRow для каждого экзамена
                        UpdateRow(student.exams.ElementAt(i));
                    }
                }
            }
        }
        
        // Метод для добавления новой записи об экзамене в таблицу
        public void UpdateRow(Exam exam)
        {
            // Создание экземпляра класса для работы с базой данных
            Database db = new Database();
            // SQL-запрос для вставки новой записи в таблицу ExamScores
            var sql = "insert into ExamScores (studentID, examID, score, date) values (@studentID, @examID, @score, @date)";
            
            try
            {
                // Использование подключения к базе данных
                using (var connection = db.getConnection())
                {
                    // Создание команды SQL с использованием подключения
                    using (var command = new SqlCommand(sql, connection))
                    {
                        // Добавление параметров в команду SQL
                        command.Parameters.Add("@studentID", SqlDbType.Int).Value = studentID;
                        command.Parameters.Add("@examID", SqlDbType.Int).Value = exam.examID;
                        command.Parameters.Add("@score", SqlDbType.Int).Value = exam.examScore;
                        command.Parameters.Add("@date", SqlDbType.Date).Value = exam.examDate;

                        // Открытие подключения к базе данных
                        connection.Open();
                        // Выполнение команды вставки записи
                        command.ExecuteNonQuery();
                        // Закрытие подключения к базе данных
                        connection.Close();
                    }
                }
            }
            catch (Exception e)
            {
                // Обработка исключения и вывод сообщения об ошибке
                Console.WriteLine($"Failed to update. Error message: {e.Message}");
            }
        }
    }
}