// Пространство имен проекта
namespace kursach
{
    // Класс репозитория для работы со студентами
    // Реализует интерфейс IRepository для типа Student
    public class StudentRepository : IRepository<Student>
    {
        // Внутренняя коллекция для хранения всех студентов
        private ICollection<Student> _students = new List<Student>();
        
        // Свойство для получения количества студентов в репозитории
        public int Length { get; private set; }

        // Метод для получения всех студентов из коллекции
        public ICollection<Student> GetAll() => _students;

        // Метод для поиска студента по уникальному идентификатору
        // Использует LINQ FirstOrDefault для поиска по studentID
        public Student GetById(int id) => _students.FirstOrDefault(s => s.studentID == id);
        
        // Метод для получения студента по индексу в коллекции
        // Использует LINQ ElementAt для доступа по индексу
        public Student GetByIndex(int index) => _students.ElementAt(index);

        // Метод для добавления нового студента в репозиторий
        public void Add(Student student)
        {
            // Генерация ID на основе текущего количества элементов + 1
            // Это предотвращает дублирование ID после удалений
            student.studentID = _students.Count + 1;
            
            // Добавление студента в коллекцию
            _students.Add(student);
            
            // Обновление счетчика длины репозитория
            Length = _students.Count;
        }

        // Метод для обновления данных существующего студента
        public void Update(Student student)
        {
            // Поиск существующего студента по ID
            var existingStudent = GetById(student.studentID);
            
            // Если студент найден, обновляем его данные
            if (existingStudent != null)
            {
                // Обновление имени студента
                existingStudent.studentName = student.studentName;
                // Обновление телефона студента
                existingStudent.studentPhone = student.studentPhone;
                // Обновление паспортных данных студента
                existingStudent.studentPassport = student.studentPassport;
                // Обновление информации об экзаменах студента
                existingStudent.exams = student.exams;
                // Обновление списка заявлений студента
                existingStudent.applications = student.applications;
            }
        }

        // Метод для удаления студента по идентификатору
        public void Delete(int id)
        {
            // Закомментированный код с циклом для удаления (альтернативный вариант)
            //for (int i = 0; i < _students.Count-1; i++)
            //{
            //    var student = _students.ElementAt(i);
            //    if (student.studentID == id) _students.Remove(student);
            //}
            
            // Поиск студента для удаления по ID
            var student = GetById(id);
            
            // Если студент найден, удаляем его из коллекции
            if (student != null)
            {
                _students.Remove(student);
                
                // Обновление счетчика длины после удаления
                Length = _students.Count;
            }
        }
    }
}