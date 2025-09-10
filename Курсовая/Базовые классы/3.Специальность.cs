// Пространство имен для проекта "kursach"
namespace kursach
{
    // Класс, представляющий специальность в учебном заведении
    public class Specialty
    {
        // Уникальный идентификатор специальности
        public int specialtyId { get; set; }
        
        // Название специальности
        public string specialtyName { get; set; }
        
        // Коллекция идентификаторов экзаменов, требуемых для поступления
        public ICollection<int> requiredExams { get; set; }
        
        // Минимальный проходной балл для поступления
        public int minScore { get; set; }
        
        // Количество свободных мест на специальности
        public int freePlaces { get; set; }
        
        // Факультет/кафедра специальности
        public string specialtyDepartment { get; set; }
        
        // Курс обучения (продолжительность в годах)
        public int specialtyCourse { get; set; }
        
        // Конструктор класса Specialty для инициализации всех свойств
        public Specialty(int id, string name, List<int> requiredExams, int minScore, int freePlaces, int course, string department)
        {
            // Установка идентификатора специальности
            specialtyId = id;
            
            // Установка названия специальности
            specialtyName = name;
            
            // Установка списка требуемых экзаменов
            this.requiredExams = requiredExams;
            
            // Установка минимального проходного балла
            this.minScore = minScore;
            
            // Установка количества свободных мест
            this.freePlaces = freePlaces;
            
            // Установка факультета/кафедры
            specialtyDepartment = department;
            
            // Установка продолжительности обучения (курс)
            specialtyCourse = course;
        }
    }
}