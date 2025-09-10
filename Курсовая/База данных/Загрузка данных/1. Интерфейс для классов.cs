using System.Data.SqlClient; // Импорт пространства имен для работы с SQL Server

namespace kursach 
{
    // Обобщенный интерфейс для загрузки данных
    // T - тип возвращаемого объекта
    // R - тип репозитория для загрузки всех данных
    internal interface ILoad<T, R>
    {
        // Метод для загрузки одного объекта из SqlDataReader
        // reader - объект для чтения данных из базы данных
        // connection - соединение с базой данных (может использоваться для дополнительных запросов)
        public T LoadSingle(SqlDataReader reader, SqlConnection connection);
        
        // Метод для загрузки всех данных в указанный репозиторий
        // repository - репозиторий, в который будут загружены данные
        public void LoadAll(R repository);
    }
}