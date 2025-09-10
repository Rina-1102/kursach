using System.Data.SqlClient;
using System.Data;

namespace kursach
{
    // Класс для обновления данных заявлений в базе данных
    public class UpdateApplicationDB : IUpdateDB<IRepository<Application>, Application>
    {
        // Метод для полного обновления таблицы Applications
        public void UpdateTable(IRepository<Application> applications)
        {
            // Создание экземпляра класса для работы с базой данных
            Database db = new Database();
            // SQL-запрос для очистки таблицы Applications
            string sql = "delete from Applications";
            
            // Использование подключения к базе данных
            using (var connection = db.getConnection())
            {
                // Создание команды SQL с использованием подключения
                using (var command = new SqlCommand(sql, connection))
                {
                    // Открытие подключения к базе данных
                    db.openConnection();
                    // Выполнение команды удаления всех записей
                    command.ExecuteNonQuery();
                    
                    // Цикл для обновления каждой заявки в репозитории
                    for (int i = 0; i < applications.Count; i++)
                    {
                        // Вызов метода UpdateRow для каждой отдельной заявки
                        UpdateRow(applications.GetByIndex(i));
                    }
                    
                    // Закрытие подключения к базе данных
                    db.closeConnection();
                }
            }
        }

        // Метод для добавления новой строки в таблицу Applications
        public void UpdateRow(Application application)
        {
            // Создание экземпляра класса для работы с базой данных
            Database db = new Database();
            // SQL-запрос для вставки новой записи в таблицу Applications
            string sql = "insert into Applications (studentID, specialtyID, submissionDate, originalDocumentSubmitted) values (@studentID, @specialtyID, @submissionDate, @originalDocumentSubmitted)";
            
            try
            {
                // Использование подключения к базе данных
                using (var connection = db.getConnection())
                {
                    // Создание команды SQL с использованием подключения
                    using (var command = new SqlCommand(sql, connection))
                    {
                        // Добавление параметров в команду SQL для безопасной передачи данных
                        command.Parameters.Add("@studentID", SqlDbType.Int).Value = application.applicationStudent.studentID;
                        command.Parameters.Add("@specialtyID", SqlDbType.Int).Value = application.applicationSpecialty.specialtyId;
                        command.Parameters.Add("@submissionDate", SqlDbType.Date).Value = application.applicationSubmissionDate;
                        command.Parameters.Add("@originalDocumentSubmitted", SqlDbType.Bit).Value = application.isOriginalDocumentSubmitted;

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