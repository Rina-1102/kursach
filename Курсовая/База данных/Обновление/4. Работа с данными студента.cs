using System.Data;
using System.Data.SqlClient;

namespace kursach
{
    // Класс для обновления данных студентов в базе данных
    public class UpdateStudentDB : IUpdateDB<IRepository<Student>, Student>
    {
        // Создание экземпляра класса для обновления экзаменационных данных
        private UpdateExamDB examDB = new UpdateExamDB();
        
        // Метод для обновления таблицы студентов
        public void UpdateTable(IRepository<Student> studentRepository)
        {
            // Создание экземпляра класса для работы с базой данных
            Database db = new Database();
            
            // Цикл по всем студентам в репозитории
            for (int i = 0; i < studentRepository.Count; i++)
            {
                // SQL-запрос для проверки существования студента
                string sql = "select * from Students where id = @id";
                
                // Использование подключения к базе данных
                using (var connection = db.getConnection())
                {
                    // Создание команды SQL с использованием подключения
                    using (var command = new SqlCommand(sql, connection))
                    {
                        // Добавление параметра ID студента в команду
                        command.Parameters.Add("@id", SqlDbType.Int).Value = studentRepository.GetByIndex(i).studentID;
                        
                        // Открытие подключения к базе данных
                        connection.Open();
                        
                        // Выполнение запроса и получение результата
                        var reader = command.ExecuteReader();
                        
                        // Проверка наличия записей в результате
                        if (reader.HasRows)
                        {
                            // Если студент существует - обновляем запись
                            UpdateRow(studentRepository.GetByIndex(i));
                        }
                        else
                        {
                            // Если студент не существует - добавляем новую запись
                            AddRow(studentRepository.GetByIndex(i));
                        }
                        
                        // Закрытие reader'а
                        reader.Close();
                        
                        // Закрытие подключения к базе данных
                        db.closeConnection();
                    }
                }
            }
            
            // Закрытие подключения к базе данных
            db.closeConnection();
        }
        
        // Метод для обновления данных существующего студента
        public void UpdateRow(Student student)
        {
            // Создание экземпляра класса для работы с базой данных
            Database db = new Database();
            
            // SQL-запрос для обновления данных студента
            string sql = "update Students set passport = @passport, name = @name, phone = @phone, email = @email where id = @id";
            
            try
            {
                // Использование подключения к базе данных
                using (var connection = db.getConnection())
                {
                    // Создание команды SQL с использованием подключения
                    using (var command = new SqlCommand(sql, connection))
                    {
                        // Добавление параметров в команду SQL
                        command.Parameters.Add("@id", SqlDbType.Int).Value = student.studentID;
                        command.Parameters.Add("@passport", SqlDbType.VarChar).Value = student.studentPassport;
                        command.Parameters.Add("@name", SqlDbType.VarChar).Value = student.studentName;
                        command.Parameters.Add("@phone", SqlDbType.VarChar).Value = student.studentPhone;
                        command.Parameters.Add("@email", SqlDbType.VarChar).Value = student.studentEmail;
						// Открытие подключения к базе данных
                        connection.Open();
                        
                        // Выполнение команды обновления
                        command.ExecuteNonQuery();
                        
                        // Закрытие подключения к базе данных
                        connection.Close();
                    }
                }
                
                // Обновление экзаменационных данных студента
                examDB.UpdateTable(student);
            }
            catch (Exception e)
            {
                // Обработка исключения и вывод сообщения об ошибке
                Console.WriteLine($"Failed to update. Error message: {e.Message}");
            }
        }
        
        // Метод для удаления студента
        public void DeleteRow(Student student, IRepository<Student> students, IRepository<Application> applications)
        {
            // Очистка списка экзаменов студента
            student.exams.Clear();
            
            // Проверка наличия заявлений у студента
            if (student.applications.Count > 0)
            {
                // Цикл по всем заявлениям
                for (int i = 0; i < applications.Count; i++)
                {
                    // Получение заявления по индексу
                    var application = applications.GetByIndex(i);
                    
                    // Проверка, принадлежит ли заявление текущему студенту
                    if (application.applicationStudent == student)
                    {
                        // Удаление заявления
                        applications.Delete(application.applicationId);
                    }
                }
            }
            
            // Удаление студента из репозитория
            students.Delete(student.studentID);
            
            // Обновление экзаменационных данных студента
            examDB.UpdateTable(student);
            
            // Обновление таблицы заявлений
            new UpdateApplicationDB().UpdateTable(applications);

            // Создание экземпляра класса для работы с базой данных
            Database db = new Database();
            
            // SQL-запрос для удаления студента из базы данных
            var sql = "delete from Students where id = @id";
            
            // Использование подключения к базе данных
            using (var connection = db.getConnection())
            {
                // Создание команды SQL с использованием подключения
                using (var command = new SqlCommand(sql, connection))
                {
                    // Добавление параметра ID студента в команду
                    command.Parameters.Add("@id", SqlDbType.Int).Value = student.studentID;
                    
                    // Открытие подключения к базе данных
                    connection.Open();
                    
                    // Выполнение команды удаления
                    command.ExecuteNonQuery();
                    
                    // Закрытие подключения к базе данных
                    connection.Close();
                }
            }
        }
        
        // Метод для добавления нового студента
        public void AddRow(Student student)
        {
            // Создание экземпляра класса для работы с базой данных
            Database db = new Database();
            
            // SQL-запрос для добавления нового студента
            string sql = "insert into Students (id, passport, name, phone, email) values (@id, @passport, @name, @phone, @email)";
            
            try
            {
                // Использование подключения к базе данных
                using (var connection = db.getConnection())
                {
					// Создание команды SQL с использованием подключения
                    using (var command = new SqlCommand(sql, connection))
                    {
                        // Добавление параметров в команду SQL
                        command.Parameters.Add("@id", SqlDbType.Int).Value = student.studentID;
                        command.Parameters.Add("@passport", SqlDbType.VarChar).Value = student.studentPassport;
                        command.Parameters.Add("@name", SqlDbType.VarChar).Value = student.studentName;
                        command.Parameters.Add("@phone", SqlDbType.VarChar).Value = student.studentPhone;
                        command.Parameters.Add("@email", SqlDbType.VarChar).Value = student.studentEmail;

                        // Открытие подключения к базе данных
                        connection.Open();
                        
                        // Выполнение команды вставки
                        command.ExecuteNonQuery();
                        
                        // Закрытие подключения к базе данных
                        connection.Close();
                    }
                }
                
                // Обновление экзаменационных данных студента
                examDB.UpdateTable(student);
            }
            catch (Exception e)
            {
                // Обработка исключения и вывод сообщения об ошибке
                Console.WriteLine($"Failed to add. Error message: {e.Message}");
            }
        }
    }
}