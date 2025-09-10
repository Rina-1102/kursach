using kursach; // Использование пространства имен kursach
using System;
using System.Collections.Generic;
using System.Linq;

namespace kursach
{
    public class AdmissionService
    {
        private IRepository<Student> studentRepository { get; } // Репозиторий для работы со студентами
        private IRepository<Specialty> specialtyRepository { get; } // Репозиторий для работы со специальностями
        private IRepository<Application> applicationRepository { get; } // Репозиторий для работы с заявками

        // Конструктор сервиса приема заявок
        public AdmissionService(IRepository<Student> studentRepository, IRepository<Specialty> specialtyRepository, IRepository<Application> applicationRepository)
        {
            this.studentRepository = studentRepository;
            this.specialtyRepository = specialtyRepository;
            this.applicationRepository = applicationRepository;
        }

        // Метод создания новой заявки
        public void CreateApplication(Student student, Specialty specialty)
        {
            // Поиск существующей заявки студента на эту специальность
            var existingApplication = student.applications.FirstOrDefault(a => a.applicationSpecialty == specialty);
            
            try
            {
                // Проверка на существующую заявку
                if (existingApplication != null)
                {
                    throw new ArgumentException("Студент уже подал заявку на эту специальность");
                }

                // Проверка лимита заявок (не более 5)
                if (student.applications.Count >= 5)
                {
                    throw new ArgumentException("Студент может подать не более 5 заявок");
                }
                
                // Создание новой заявки
                var newApplication = new Application(student, specialty, DateTime.Today, false);
                
                // Добавление заявки в коллекцию студента
                student.applications.Add(newApplication);
                
                // Сохранение заявки в репозитории
                applicationRepository.Add(newApplication);
            }
            catch (Exception e)
            {
                // Обработка исключений
                Console.Clear();
                Console.WriteLine(e.Message);
                Console.ReadKey(true);
            }
        }

        // Метод удаления заявки
        public void RemoveApplication(Application application)
        {
            // Удаление заявки из коллекции студента
            application.applicationStudent.applications.Remove(application);
            
            // Удаление заявки из репозитория
            applicationRepository.Delete(application.applicationId);
        }

        // Метод создания списка заявок по специальности
        public ICollection<Application> CreateApplicationList(Specialty specialty)
        {
            ICollection<Application> list = new List<Application>(); // Создание пустого списка заявок
            
            // Перебор всех заявок в репозитории
            for (int i = 0; i < applicationRepository.Length; i++)
            {
                Application application = applicationRepository.GetByIndex(i); // Получение заявки по индексу
                
                // Проверка соответствия специальности
                if (application.applicationSpecialty == specialty)
                {
                    application.applicationExamValue = 0; // Обнуление баллов
                    
                    // Расчет суммы баллов за экзамены
                    for (int j = 0; j < application.applicationStudent.exams.Count; j++)
                    {
                        // Проверка, требуется ли экзамен для специальности
                        if (specialty.requiredExams.Contains(application.applicationStudent.exams.ElementAt(j).examID)){
                            // Добавление баллов экзамена к общему значению
                            application.applicationExamValue += application.applicationStudent.exams.ElementAt(j).examScore;
                        }
                    }
                    
                    list.Add(application); // Добавление заявки в список
                }
            }
            
            // Сортировка списка по убыванию баллов
            var sortedList = list.OrderByDescending(x => x.applicationExamValue).ToList();
            
            return sortedList; // Возврат отсортированного списка
        }

        // Метод создания списка заявок по студенту
        public ICollection<Application> CreateApplicationList(Student student)
        {
            ICollection<Application> list = new List<Application>(); // Создание пустого списка заявок
            
            // Перебор всех заявок в репозитории
            for (int i = 0; i < applicationRepository.Length; i++)
            {
                Application application = applicationRepository.GetByIndex(i); // Получение заявки по индексу
                
                // Проверка соответствия студента
                if (application.applicationStudent == student)
                {
                    application.applicationExamValue = 0; // Обнуление баллов
                    
                    // Расчет суммы баллов за экзамены
                    for (int j = 0; j < application.applicationStudent.exams.Count; j++)
                    {
                        // Проверка, требуется ли экзамен для специальности
                        if (application.applicationSpecialty.requiredExams.Contains(application.applicationStudent.exams.ElementAt(j).examID))
                        {
                            // Добавление баллов экзамена к общему значению
                            application.applicationExamValue += application.applicationStudent.exams.ElementAt(j).examScore;
                        }
                    }
                    
                    list.Add(application); // Добавление заявки в список
                }
            }
            
            // Сортировка списка по убыванию баллов
            var sortedList = list.OrderByDescending(x => x.applicationExamValue).ToList();
            
            return sortedList; // Возврат отсортированного списка
        }
    }
}

