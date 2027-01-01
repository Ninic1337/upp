using System;
using teamwork;

class Program
{
    static void Main(string[] args)
    {
        Person person1 = new Person("Иван", "Иванов", new DateTime(2004, 5, 12));
        Person person2 = new Person("Иван", "Иванов", new DateTime(2004, 5, 12));

        Console.WriteLine("Ссылки на объекты Person равны: " + ReferenceEquals(person1, person2));
        Console.WriteLine("Объекты Person равны: " + person1.Equals(person2));
        Console.WriteLine("Хэш-код person1: " + person1.GetHashCode());
        Console.WriteLine("Хэш-код person2: " + person2.GetHashCode());
        Console.WriteLine();

        Student student = new Student(new Person("Мария", "Петрова", new DateTime(2003, 11, 3)), Education.Bachelor, 301);

        student.AddExams(
            new Exam("Математика", 5, new DateTime(2025, 6, 10)),
            new Exam("Физика", 3, new DateTime(2025, 6, 12)),
            new Exam("Информатика", 4, new DateTime(2025, 6, 14)));

        student.AddTests(
            new Test("Математика", true),
            new Test("Физика", false),
            new Test("История", true));

        Console.WriteLine("Данные объекта Student:");
        Console.WriteLine(student.ToString());

        Console.WriteLine("Свойство типа Person для объекта Student:");
        Console.WriteLine(student.Data.ToString());
        Console.WriteLine();

        Student copy = (Student)student.DeepCopy();

        student.Data = new Person("Алексей", "Смирнов", new DateTime(2002, 1, 15));
        student.GroupNumber = 302;
        student.AddExams(new Exam("Химия", 4, new DateTime(2025, 6, 16)));
        student.AddTests(new Test("Химия", true));

        Console.WriteLine("Полная копия объекта Student:");
        Console.WriteLine(copy.ToString());

        Console.WriteLine("Исходный объект Student после изменений:");
        Console.WriteLine(student.ToString());

        try
        {
            student.GroupNumber = 50;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        Console.WriteLine();

        Console.WriteLine("Все зачеты и экзамены:");
        foreach (object item in student.GetAll())
        {
            Console.WriteLine(item.ToString());
        }
        Console.WriteLine();

        Console.WriteLine("Экзамены с оценкой выше 3:");
        foreach (Exam exam in student.GetExamsWithMark(3))
        {
            Console.WriteLine(exam.ToString());
        }
        Console.WriteLine();

        Console.WriteLine("Предметы, которые есть и в зачетах, и в экзаменах:");
        foreach (string subject in student)
        {
            Console.WriteLine(subject);
        }
        Console.WriteLine();

        Console.WriteLine("Сданные зачеты и сданные экзамены:");
        foreach (object item in student.GetPassedTestsAndExams())
        {
            Console.WriteLine(item.ToString());
        }
        Console.WriteLine();

        Console.WriteLine("Сданные зачеты, для которых сдан и экзамен:");
        foreach (Test test in student.GetPassedTestsWithExam())
        {
            Console.WriteLine(test.ToString());
        }

        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
