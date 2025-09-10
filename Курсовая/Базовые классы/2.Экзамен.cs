// Пространство имен для проекта "kursach"
namespace kursach
{
    // Класс, представляющий экзамен
    public class Exam
    {
        // Уникальный идентификатор экзамена (только для чтения)
        public int examID { get; }
        
        // Название экзамена
        public string examName { get; set; }
        
        // Балл, полученный за экзамен
        public int examScore { get; set; }
        
        // Дата проведения экзамена
        public DateTime examDate { get; set; }
        
        // Конструктор класса Exam для инициализации всех свойств
        public Exam(int id, string name, int score, DateTime date)
        { 
            // Установка идентификатора экзамена
            examID = id;
            
            // Установка названия экзамена
            examName = name;
            
            // Установка балла за экзамен
            examScore = score;
            
            // Установка даты экзамена
            examDate = date;
        }
    }
}