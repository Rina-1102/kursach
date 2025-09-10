// Пространство имен для проекта "kursach"
namespace kursach
{
    // Класс, представляющий студента/абитуриента
    public class Student
    {
        // Уникальный идентификатор студента
        public int studentID { get; set; }
        
        // Паспортные данные студента
        public string studentPassport { get; set; }
        
        // ФИО студента
        public string studentName { get; set; }
        
        // Контактный телефон студента
        public string studentPhone { get; set; }
        
        // Электронная почта студента
        public string studentEmail { get; set; }

        // Коллекция экзаменов, сданных студентом
        public ICollection<Exam> exams { get; set; } = new List<Exam>();
        
        // Коллекция заявлений, поданных студентом
        public ICollection<Application> applications { get; set; } = new List<Application>();

        // Конструктор класса Student для инициализации основных свойств
        public Student(int id, string passport, string name, string phone, string email)
        {
            // Установка идентификатора студента
            studentID = id;
            
            // Установка паспортных данных
            studentPassport = passport;
            
            // Установка ФИО студента
            studentName = name;
            
            // Установка контактного телефона
            studentPhone = phone;
            
            // Установка электронной почты
            studentEmail = email;
        }
        
        // Метод для добавления экзамена в коллекцию студента
        public void AddExam(Exam exam)
        {
            // Добавление экзамена в список экзаменов студента
            exams.Add(exam);
        }
    }
}