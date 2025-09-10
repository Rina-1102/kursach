using System.Data.SqlClient;

namespace kursach
{
    // Класс для управления подключением к базе данных
    public class Database
    {
        // Приватное свойство для хранения подключения к базе данных
        // Строка подключения указывает на сервер NOBODY, базу данных AdmissionComm
        // с использованием встроенной аутентификации Windows и поддержкой множественных активных результирующих наборов
        SqlConnection sqlConnection { get; set; } = new SqlConnection(@"Data Source=NOBODY;Initial Catalog=AdmissionComm;Integrated Security=True;MultipleActiveResultSets=True");

        // Метод для открытия подключения к базе данных
        public void openConnection()
        {
            // Проверка текущего состояния подключения
            if (sqlConnection.State == System.Data.ConnectionState.Closed)
            {
                // Если подключение закрыто - открываем его
                sqlConnection.Open();
            }
        }

        // Метод для закрытия подключения к базе данных
        public void closeConnection()
        {
            // Проверка текущего состояния подключения
            if (sqlConnection.State == System.Data.ConnectionState.Open)
            {
                // Если подключение открыто - закрываем его
                sqlConnection.Close();
            }
        }

        // Метод для получения текущего подключения к базе данных
        public SqlConnection getConnection()
        {
            // Возврат объекта подключения
            return sqlConnection;
        }
    }
}


//код реализует класс Database,который служит оберткой для работы с 
//подключением к SQL Server. Класс предоставляет методы для управления 
//состоянием подключения: открытия, закрытия и получения ссылки 
//на подключение. Строка подключения жестко задана и указывает на сервер
// NOBODY с использованием встроенной аутентификации Windows.