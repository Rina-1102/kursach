// Пространство имен для проекта "kursach"
namespace kursach
{
    // Класс, представляющий заявление абитуриента
    public class Application
    {
        // Уникальный идентификатор заявления
        public int applicationId { get; set; }
        
        // Студент, подавший заявление
        public Student applicationStudent { get; set; }
        
        // Специальность, на которую подано заявление
        public Specialty applicationSpecialty { get; set; }
        
        // Флаг, указывающий подан ли оригинал документа
        public bool isOriginalDocumentSubmitted { get; set; }
        
        // Дата подачи заявления
        public DateTime applicationSubmissionDate { get; set; }
        
        // Баллы за вступительный экзамен
        public int applicationExamValue { get; set; }

        // Конструктор класса Application
        public Application(Student student, Specialty specialty, DateTime date, bool isOriginal)
        {
            // Инициализация студента
            applicationStudent = student;
            
            // Инициализация специальности
            applicationSpecialty = specialty;
            
            // Инициализация даты подачи
            applicationSubmissionDate = date;
            
            // Инициализация флага оригинала документа
            isOriginalDocumentSubmitted = isOriginal;
        }

        // Метод для подачи оригиналов документов
        public void SubmitOriginalDocument()
        {
            // Блок try-catch для обработки возможных исключений
            try
            {
                // Проверка всех заявлений студента
                foreach (var application in applicationStudent.applications)
                {
                    // Если найдено заявление с уже поданным оригиналом
                    if (application.isOriginalDocumentSubmitted)
                    {
                        // Генерация исключения с сообщением об ошибке
                        throw new InvalidOperationException("Оригинал заявления уже подан. Для начала отзовите предыдущий!");
                    }
                }
                
                // Установка флага подачи оригинала в true
                isOriginalDocumentSubmitted = true;
            }
            // Обработка исключений
            catch (Exception e)
            {
                // Очистка консоли
                Console.Clear();
                
                // Вывод сообщения об ошибке
                Console.WriteLine(e.Message);
                
                // Ожидание нажатия клавиши пользователем
                Console.ReadKey(true);
            }
        }
    }
}