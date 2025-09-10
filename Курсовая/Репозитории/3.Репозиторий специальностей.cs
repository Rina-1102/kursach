// Пространство имен проекта
namespace kursach
{
    // Класс репозитория для работы со специальностями
    // Реализует интерфейс IRepository для типа Specialty
    public class SpecialtyRepository : IRepository<Specialty>
    {
        // Внутренняя коллекция для хранения всех специальностей
        private ICollection<Specialty> _specialties = new List<Specialty>();

        // Свойство для получения количества специальностей в репозитории
        public int Length { get; private set; }

        // Метод для получения всех специальностей из коллекции
        public ICollection<Specialty> GetAll() => _specialties;

        // Метод для поиска специальности по уникальному идентификатору
        // Использует LINQ FirstOrDefault для поиска по specialtyId
        public Specialty GetById(int id) => _specialties.FirstOrDefault(s => s.specialtyId == id);

        // Метод для получения специальности по индексу в коллекции
        // Использует LINQ ElementAt для доступа по индексу
        public Specialty GetByIndex(int index) => _specialties.ElementAt(index);

        // Метод для добавления новой специальности в репозиторий
        public void Add(Specialty specialty)
        {
            // Генерация ID на основе текущего количества элементов + 1
            // Это предотвращает дублирование ID после удалений
            specialty.specialtyId = _specialties.Count + 1;
            
            // Добавление специальности в коллекцию
            _specialties.Add(specialty);
            
            // Обновление счетчика длины репозитория
            Length = _specialties.Count;
        }

        // Метод для обновления данных существующей специальности
        public void Update(Specialty specialty)
        {
            // Поиск существующей специальности по ID
            var existingSpecialty = GetById(specialty.specialtyId);
            
            // Если специальность найдена, обновляем ее данные
            if (existingSpecialty != null)
            {
                // Обновление названия специальности
                existingSpecialty.specialtyName = specialty.specialtyName;
                // Обновление кафедры/факультета специальности
                existingSpecialty.specialtyDepartment = specialty.specialtyDepartment;
                // Обновление списка требуемых экзаменов
                existingSpecialty.requiredExams = specialty.requiredExams;
                // Обновление количества свободных мест
                existingSpecialty.freePlaces = specialty.freePlaces;
            }
        }

        // Метод для удаления специальности по идентификатору
        public void Delete(int id)
        {
            // Поиск специальности для удаления по ID
            var specialtyToRemove = GetById(id);
            
            // Если специальность найдена, удаляем ее из коллекции
            if (specialtyToRemove != null)
            {
                _specialties.Remove(specialtyToRemove);
                
                // Обновление счетчика длины после удаления
                Length = _specialties.Count;
            }
        }
    }
}