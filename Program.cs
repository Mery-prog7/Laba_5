using System;
using System.Collections.Generic;
using System.IO;

namespace UniversitySystem
{
    //интерфейсы
    public interface IPrintable
    {
        void Print();
    }

    public interface IGradeable
    {
        double CalculateAverage();
        bool IsExcellent();
    }

    public interface IEventNotifier
    {
        event EventHandler<string> ErrorOccurred;
    }

    // класс студента
    public class Student : IPrintable, IGradeable, IEventNotifier
    {
        public string LastName { get; set; }
        public List<int> Grades { get; set; } = new List<int>();
        public event EventHandler<string> ErrorOccurred;

        public Student(string lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Фамилия не может быть пустой");
            LastName = lastName;
        }

        public double CalculateAverage()
        {
            if (Grades.Count == 0) return 0;

            int sum = 0;
            foreach (var grade in Grades)
                sum += grade;

            return (double)sum / Grades.Count;
        }

        public bool IsExcellent()
        {
            if (Grades.Count == 0) return false;
            foreach (var grade in Grades)
                if (grade != 5) return false;
            return true;
        }

        public void Print()
        {
            Console.Write($"Студент: {LastName} | Оценки: ");
            foreach (var grade in Grades) Console.Write($"{grade} ");
            Console.WriteLine($"(средний: {CalculateAverage():F2})");
        }

        public void AddGrade(int grade)
        {
            if (grade < 2 || grade > 5)
            {
                OnError($"Недопустимая оценка: {grade}");
                return;
            }
            Grades.Add(grade);
        }

        public void TestExceptions()
        {
            // 1. StackOverflowException (имитация)
            try { throw new StackOverflowException("Переполнение стека"); }
            catch (StackOverflowException ex) { OnError($"StackOverflowException: {ex.Message}"); }

            // 2. ArrayTypeMismatchException
            try
            {
                string[] arr = new string[1];
                object[] objArr = arr;
                objArr[0] = 123;
            }
            catch (ArrayTypeMismatchException ex) { OnError($"ArrayTypeMismatchException: {ex.Message}"); }

            // 3. DivideByZeroException - ИСПРАВЛЕНО
            try
            {
                int x = 10;
                int y = 0;
                int z = x / y; // Правильный способ вызвать DivideByZeroException
            }
            catch (DivideByZeroException ex) { OnError($"DivideByZeroException: {ex.Message}"); }

            // 4. IndexOutOfRangeException
            try { int[] arr = new int[1]; int y = arr[10]; }
            catch (IndexOutOfRangeException ex) { OnError($"IndexOutOfRangeException: {ex.Message}"); }

            // 5. InvalidCastException
            try { object obj = "текст"; int num = (int)obj; }
            catch (InvalidCastException ex) { OnError($"InvalidCastException: {ex.Message}"); }

            // 6. OutOfMemoryException
            try { throw new OutOfMemoryException("Недостаточно памяти"); }
            catch (OutOfMemoryException ex) { OnError($"OutOfMemoryException: {ex.Message}"); }

            // 7. OverflowException
            try { checked { int max = int.MaxValue; max++; } }
            catch (OverflowException ex) { OnError($"OverflowException: {ex.Message}"); }
        }

        protected virtual void OnError(string message)
        {
            ErrorOccurred?.Invoke(this, message);
        }

        public override string ToString() => $"{LastName} (средний: {CalculateAverage():F2})";
    }

    // НАСЛЕДОВАННЫЙ КЛАСС С ПЕРЕОПРЕДЕЛЕННЫМ СОБЫТИЕМ 
    public class ExtendedStudent : Student
    {
        // Переопределяем событие
        public new event EventHandler<string> ErrorOccurred;

        public ExtendedStudent(string lastName) : base(lastName)
        {
            // Перехватываем событие из базового класса
            base.ErrorOccurred += (sender, msg) =>
                OnError($"Базовый класс: {msg}");
        }

        // Переопределяем метод с дополнительной логикой
        public new void AddGrade(int grade)
        {
            try
            {
                if (grade < 0) throw new ArgumentException("Оценка не может быть отрицательной");
                base.AddGrade(grade);
            }
            catch (Exception ex)
            {
                OnError($"ExtendedStudent.AddGrade: {ex.Message}");
            }
        }

        protected new virtual void OnError(string message)
        {
            ErrorOccurred?.Invoke(this, $"Расширенный студент: {message}");
        }
    }

    //  КЛАСС ГРУППЫ
    public class Group
    {
        public string Name { get; set; }
        public List<Student> Students { get; set; } = new List<Student>();
        public event EventHandler<string> OnGroupError;

        public Group(string name)
        {
            Name = name;
        }

        public void AddStudent(Student student)
        {
            Students.Add(student);
            student.ErrorOccurred += (sender, msg) =>
                OnGroupError?.Invoke(this, $"Студент {student.LastName}: {msg}");
        }

        public double GetAverage()
        {
            if (Students.Count == 0) return 0;
            double total = 0;
            int count = 0;
            foreach (var student in Students)
            {
                total += student.CalculateAverage();
                count++;
            }
            return count > 0 ? total / count : 0;
        }

        public override string ToString() => $"Группа {Name} (студентов: {Students.Count})";
    }

    //  КЛАСС КУРСА 
    public class Course
    {
        public int Number { get; set; }
        public List<Group> Groups { get; set; } = new List<Group>();
        public event EventHandler<string> OnCourseError;

        public Course(int number)
        {
            Number = number;
        }

        public void AddGroup(Group group)
        {
            Groups.Add(group);
            group.OnGroupError += (sender, msg) =>
                OnCourseError?.Invoke(this, $"Группа {group.Name}: {msg}");
        }

        public override string ToString() => $"Курс {Number} (групп: {Groups.Count})";
    }

    //  КЛАСС ИНСТИТУТА 
    public class Institute
    {
        public string Name { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();
        public event EventHandler<string> OnInstituteError;

        public Institute(string name)
        {
            Name = name;
        }

        public void AddCourse(Course course)
        {
            Courses.Add(course);
            course.OnCourseError += (sender, msg) =>
                OnInstituteError?.Invoke(this, $"Курс {course.Number}: {msg}");
        }

        public override string ToString() => $"Институт {Name} (курсов: {Courses.Count})";
    }

    // ОСНОВНАЯ ПРОГРАММА 
    class Program
    {
        static List<Institute> institutes = new List<Institute>();

        // Делегат для работы со студентами
        delegate void StudentAction(Student student);
        // Делегат для работы с группами
        delegate void GroupAction(Group group);

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Создаем тестовые данные
            var institute = new Institute("Информационных технологий");
            institute.OnInstituteError += (s, m) => Console.WriteLine($"Ошибка института: {m}");

            var course1 = new Course(1);
            course1.OnCourseError += (s, m) => Console.WriteLine($"Ошибка курса: {m}");

            var course3 = new Course(3);
            course3.OnCourseError += (s, m) => Console.WriteLine($"Ошибка курса: {m}");

            var group1 = new Group("ИТ-21");
            group1.OnGroupError += (s, m) => Console.WriteLine($"Ошибка группы: {m}");

            var group2 = new Group("ИТ-31");
            group2.OnGroupError += (s, m) => Console.WriteLine($"Ошибка группы: {m}");

            // Создаем обычного студента
            var student1 = new Student("Иванов");
            student1.ErrorOccurred += (s, m) => Console.WriteLine($"Ошибка студента: {m}");
            student1.AddGrade(5);
            student1.AddGrade(4);

            // Создаем расширенного студента с переопределенным событием
            var student2 = new ExtendedStudent("Петров");
            student2.ErrorOccurred += (s, m) => Console.WriteLine($"Ошибка (расширенный): {m}");
            student2.AddGrade(5);
            student2.AddGrade(5);

            // Создаем студента для теста исключений
            var student3 = new Student("Сидоров");
            student3.ErrorOccurred += (s, m) =>
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($" ИСКЛЮЧЕНИЕ: {m}");
                Console.ResetColor();
            };

            group1.AddStudent(student1);
            group1.AddStudent(student2);
            group2.AddStudent(student3);

            course1.AddGroup(group1);
            course3.AddGroup(group2);

            institute.AddCourse(course1);
            institute.AddCourse(course3);

            institutes.Add(institute);

            while (true)
            {
                ShowMenu();
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddInstitute(); break;
                    case "2": AddCourse(); break;
                    case "3": AddGroup(); break;
                    case "4": AddStudent(); break;
                    case "5": ShowAllData(); break;
                    case "6": FindExcellentStudents(); break;
                    case "7": SaveResults(); break;
                    case "8": TestStudentActions(); break;
                    case "9": TestGroupActions(); break;
                    case "10": DemoStudentExceptions(student3); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор"); break;
                }
                Console.WriteLine();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n СИСТЕМА УПРАВЛЕНИЯ УНИВЕРСИТЕТОМ (ЛР №5)");
            Console.WriteLine("1. Добавить институт");
            Console.WriteLine("2. Добавить курс");
            Console.WriteLine("3. Добавить группу");
            Console.WriteLine("4. Добавить студента");
            Console.WriteLine("5. Показать все данные");
            Console.WriteLine("6. Найти отличников");
            Console.WriteLine("7. Сохранить результаты");
            Console.WriteLine("8. Тест действий со студентами (делегат)");
            Console.WriteLine("9. Тест действий с группами (делегат)");
            Console.WriteLine("10. Демонстрация исключений студента");
            Console.WriteLine("0. Выход");
        }

        static void AddInstitute()
        {
            Console.Write("Введите название института: ");
            string name = Console.ReadLine();
            var institute = new Institute(name);
            institute.OnInstituteError += (s, m) => Console.WriteLine($"Ошибка: {m}");
            institutes.Add(institute);
            Console.WriteLine("Институт добавлен");
        }

        static void AddCourse()
        {
            if (institutes.Count == 0) { Console.WriteLine("Сначала добавьте институт"); return; }

            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
                Console.WriteLine($"{i + 1}. {institutes[i].Name}");

            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= institutes.Count)
            {
                Console.Write("Введите номер курса: ");
                if (int.TryParse(Console.ReadLine(), out int number))
                {
                    var course = new Course(number);
                    course.OnCourseError += (s, m) => Console.WriteLine($"Ошибка: {m}");
                    institutes[index - 1].AddCourse(course);
                    Console.WriteLine("Курс добавлен");
                }
            }
        }

        static void AddGroup()
        {
            if (institutes.Count == 0) { Console.WriteLine("Сначала добавьте институт"); return; }

            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
                Console.WriteLine($"{i + 1}. {institutes[i].Name}");

            if (int.TryParse(Console.ReadLine(), out int instIndex) && instIndex >= 1 && instIndex <= institutes.Count)
            {
                var institute = institutes[instIndex - 1];
                if (institute.Courses.Count == 0) { Console.WriteLine("Сначала добавьте курс"); return; }

                Console.WriteLine("Выберите курс:");
                for (int i = 0; i < institute.Courses.Count; i++)
                    Console.WriteLine($"{i + 1}. {institute.Courses[i].Number} курс");

                if (int.TryParse(Console.ReadLine(), out int courseIndex) && courseIndex >= 1 && courseIndex <= institute.Courses.Count)
                {
                    Console.Write("Введите название группы: ");
                    string name = Console.ReadLine();
                    var group = new Group(name);
                    group.OnGroupError += (s, m) => Console.WriteLine($"Ошибка: {m}");
                    institute.Courses[courseIndex - 1].AddGroup(group);
                    Console.WriteLine("Группа добавлена");
                }
            }
        }

        static void AddStudent()
        {
            if (institutes.Count == 0) { Console.WriteLine("Сначала добавьте институт"); return; }

            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
                Console.WriteLine($"{i + 1}. {institutes[i].Name}");

            if (int.TryParse(Console.ReadLine(), out int instIndex) && instIndex >= 1 && instIndex <= institutes.Count)
            {
                var institute = institutes[instIndex - 1];
                if (institute.Courses.Count == 0) { Console.WriteLine("Сначала добавьте курс"); return; }

                Console.WriteLine("Выберите курс:");
                for (int i = 0; i < institute.Courses.Count; i++)
                    Console.WriteLine($"{i + 1}. {institute.Courses[i].Number} курс");

                if (int.TryParse(Console.ReadLine(), out int courseIndex) && courseIndex >= 1 && courseIndex <= institute.Courses.Count)
                {
                    var course = institute.Courses[courseIndex - 1];
                    if (course.Groups.Count == 0) { Console.WriteLine("Сначала добавьте группу"); return; }

                    Console.WriteLine("Выберите группу:");
                    for (int i = 0; i < course.Groups.Count; i++)
                        Console.WriteLine($"{i + 1}. {course.Groups[i].Name}");

                    if (int.TryParse(Console.ReadLine(), out int groupIndex) && groupIndex >= 1 && groupIndex <= course.Groups.Count)
                    {
                        Console.Write("Введите фамилию студента: ");
                        string lastName = Console.ReadLine();

                        Console.Write("Обычный (1) или расширенный (2) студент? ");
                        Student student;

                        if (Console.ReadLine() == "2")
                        {
                            student = new ExtendedStudent(lastName);
                            student.ErrorOccurred += (s, m) => Console.WriteLine($"Ошибка (расширенный): {m}");
                        }
                        else
                        {
                            student = new Student(lastName);
                            student.ErrorOccurred += (s, m) => Console.WriteLine($"Ошибка: {m}");
                        }

                        Console.Write("Введите оценки через пробел (2-5): ");
                        string[] grades = Console.ReadLine().Split(' ');
                        foreach (string grade in grades)
                            if (int.TryParse(grade, out int g)) student.AddGrade(g);

                        course.Groups[groupIndex - 1].AddStudent(student);
                        Console.WriteLine("Студент добавлен");
                    }
                }
            }
        }

        static void ShowAllData()
        {
            if (institutes.Count == 0) { Console.WriteLine("Данных нет"); return; }

            foreach (var institute in institutes)
            {
                Console.WriteLine($"\n{institute}");
                foreach (var course in institute.Courses)
                {
                    Console.WriteLine($"  {course}");
                    foreach (var group in course.Groups)
                    {
                        Console.WriteLine($"    {group} (средний: {group.GetAverage():F2})");
                        foreach (var student in group.Students)
                        {
                            Console.Write("      ");
                            student.Print();
                        }
                    }
                }
            }
        }

        static void FindExcellentStudents()
        {
            Console.WriteLine("\nОТЛИЧНИКИ:");
            bool found = false;
            foreach (var institute in institutes)
                foreach (var course in institute.Courses)
                    foreach (var group in course.Groups)
                        foreach (var student in group.Students)
                            if (student.IsExcellent())
                            {
                                Console.WriteLine($"{student.LastName} - {institute.Name}, к.{course.Number}, г.{group.Name}");
                                found = true;
                            }
            if (!found) Console.WriteLine("Отличников не найдено");
        }

        static void SaveResults()
        {
            try
            {
                using (var writer = new StreamWriter("results.txt"))
                {
                    writer.WriteLine("ОТЧЕТ");
                    foreach (var institute in institutes)
                    {
                        writer.WriteLine($"{institute.Name}");
                        foreach (var course in institute.Courses)
                        {
                            writer.WriteLine($"  Курс {course.Number}");
                            foreach (var group in course.Groups)
                            {
                                writer.WriteLine($"    {group.Name}: {group.GetAverage():F2}");
                                foreach (var student in group.Students)
                                    writer.WriteLine($"      {student}");
                            }
                        }
                    }
                }
                Console.WriteLine("Сохранено в results.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void TestStudentActions()
        {
            // Собираем всех студентов
            var allStudents = new List<Student>();
            foreach (var institute in institutes)
                foreach (var course in institute.Courses)
                    foreach (var group in course.Groups)
                        allStudents.AddRange(group.Students);

            if (allStudents.Count == 0) { Console.WriteLine("Нет студентов"); return; }

            Console.WriteLine("Выберите студента:");
            for (int i = 0; i < allStudents.Count; i++)
                Console.WriteLine($"{i + 1}. {allStudents[i].LastName}");

            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= allStudents.Count)
            {
                var student = allStudents[index - 1];

                // Многоадресный делегат
                StudentAction actions = null;
                actions += (s) => { Console.WriteLine("\n1. Информация:"); s.Print(); };
                actions += (s) => { Console.WriteLine("\n2. Отличник? " + (s.IsExcellent() ? "Да" : "Нет")); };
                actions += (s) => { Console.WriteLine("\n3. Средний балл: " + s.CalculateAverage().ToString("F2")); };
                actions += (s) => { Console.WriteLine("\n4. Добавляю оценку 5"); s.AddGrade(5); };

                if (actions != null)
                    actions(student);
            }
        }

        static void TestGroupActions()
        {
            // Собираем все группы
            var allGroups = new List<Group>();
            foreach (var institute in institutes)
                foreach (var course in institute.Courses)
                    allGroups.AddRange(course.Groups);

            if (allGroups.Count == 0) { Console.WriteLine("Нет групп"); return; }

            Console.WriteLine("Выберите группу:");
            for (int i = 0; i < allGroups.Count; i++)
                Console.WriteLine($"{i + 1}. {allGroups[i].Name}");

            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= allGroups.Count)
            {
                var group = allGroups[index - 1];

                // Многоадресный делегат
                GroupAction actions = null;
                actions += (g) => { Console.WriteLine("\n1. Информация: " + g); };
                actions += (g) => { Console.WriteLine("\n2. Средний балл группы: " + g.GetAverage().ToString("F2")); };
                actions += (g) => { Console.WriteLine("\n3. Количество студентов: " + g.Students.Count); };

                if (actions != null)
                    actions(group);
            }
        }

        static void DemoStudentExceptions(Student student)
        {
            Console.WriteLine("\nДЕМОНСТРАЦИЯ 7 ИСКЛЮЧЕНИЙ:");
            Console.WriteLine("=========================");
            student.TestExceptions();
            Console.WriteLine("\nДемонстрация завершена!");
        }
    }
}