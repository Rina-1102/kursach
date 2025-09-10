using System.Data.SqlClient; // Импорт пространства имен для работы с SQL Server

namespace kursach 
{
    // Класс для загрузки специальностей из базы данных
    // Реализует интерфейс ILoad для работы с объектами Specialty и репозиторием IRepository<Specialty>
    internal class LoadSpecialties : ILoad<Specialty, IRepository<Specialty>>
    {
        Database database = new Database(); // Создание экземпляра класса для работы с базой данных
        
        // Метод для загрузки всех специальностей в репозиторий
        public void LoadAll(IRepository<Specialty> repository)
        {
            using (SqlConnection connection = database.getConnection()) // Получение и использование соединения с базой данных
            {
                connection.Open(); // Открытие соединения с базой данных
                using (SqlCommand command = new SqlCommand(
                    $"select s.id, s.name, minScore, freePlaces, course, d.name from Specialty s join Department d on d.id = s.departmentId", 
                    connection)) // Создание SQL-команды для выборки всех специальностей с информацией о кафедрах
                {
                    using (SqlDataReader reader = command.ExecuteReader()) // Выполнение команды и получение reader'а для чтения данных
                    {
                        while (reader.Read()) // Чтение данных построчно
                        {
                            repository.Add(LoadSingle(reader, connection)); // Загрузка одиночной специальности и добавление в репозиторий
                        }
                    }
                }
            }
        }
        
        // Метод для создания объекта Specialty из данных reader'а
        public Specialty LoadSingle(SqlDataReader reader, SqlConnection connection) 
        {
            // Создание объекта специальности с основными данными из reader'а
            Specialty specialty = new Specialty(
                reader.GetInt32(0), // Получение ID специальности из первого столбца
                reader.GetString(1), // Получение названия специальности из второго столбца
                new List<int>(), // Создание пустого списка для требуемых экзаменов
                reader.GetInt32(2), // Получение минимального балла из третьего столбца
                reader.GetInt32(3), // Получение количества свободных мест из четвертого столбца
                reader.GetInt32(4), // Получение номера курса из пятого столбца
                reader.GetString(5) // Получение названия кафедры из шестого столбца
            );

            // Дополнительный запрос для получения списка требуемых экзаменов для этой специальности
            using (SqlCommand ncommand = new SqlCommand(
                $"select examId from RequiredExams where specialtyId = {specialty.specialtyId}", 
                connection)) // Создание SQL-команды для выборки ID требуемых экзаменов
            {
                using (SqlDataReader innerReader = ncommand.ExecuteReader()) // Выполнение команды и получение reader'а для чтения данных
                {
                    while (innerReader.Read()) // Чтение данных построчно
                    {
                        specialty.requiredExams.Add(innerReader.GetInt32(0)); // Добавление ID экзамена в список требуемых экзаменов
                    }
                }
            }
            return specialty; // Возврат созданного объекта специальности
        }
    }
}