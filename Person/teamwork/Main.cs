using System;
using System.Text;
using teamwork;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        // 1. Создать один объект типа Student и вывести его ToShortString().
        Student student = new Student(
            new Person("Иван", "Иванов", new DateTime(2004, 5, 12)),
            Education.Bachelor,
            41);

        Console.WriteLine("1. Краткие данные студента (ToShortString):");
        Console.WriteLine(student.ToShortString());
        Console.WriteLine();

        // 2. Вывести значения индексатора для всех значений Education.
        Console.WriteLine("2. Значения индексатора:");
        Console.WriteLine($"Education.Specialist:      {student[Education.Specialist]}");
        Console.WriteLine($"Education.Bachelor:        {student[Education.Bachelor]}");
        Console.WriteLine($"Education.SecondEducation: {student[Education.SecondEducation]}");
        Console.WriteLine();

        // 3. Присвоить значения всем свойствам Student и вывести ToString().
        student.Data = new Person("Мария", "Петрова", new DateTime(2003, 11, 3));
        student.Education = Education.SecondEducation;
        student.GroupNumber = 32;
        student.Exams = new Exam[]
        {
            new Exam("Математика", 5, new DateTime(2025, 6, 10))
        };

        Console.WriteLine("3. Данные студента после присвоения свойств (ToString):");
        Console.WriteLine(student.ToString());
        Console.WriteLine();

        // 4. Добавить экзамены через AddExams(params Exam[]) и вывести ToString().
        student.AddExams(
            new Exam("Физика", 4, new DateTime(2025, 6, 12)),
            new Exam("Информатика", 5, new DateTime(2025, 6, 14)));

        Console.WriteLine("4. Данные студента после AddExams (ToString):");
        Console.WriteLine(student.ToString());
        Console.WriteLine();

        // 5. Сравнение времени операций с массивами Exam.
        Console.Write("5. Введите nrow и ncolumn (разделители: пробел, запятая, ; или |): ");
        string input = Console.ReadLine() ?? string.Empty;
        char[] separators = { ' ', ',', ';', '|' };
        string[] parts = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);
        int nrow = int.Parse(parts[0]);
        int ncolumn = int.Parse(parts[1]);
        int total = nrow * ncolumn;

        // Выделение памяти и инициализация элементов - вне замеряемых блоков.
        Exam[] oneDimensional = new Exam[total];
        for (int i = 0; i < oneDimensional.Length; i++)
        {
            oneDimensional[i] = new Exam();
        }

        Exam[,] rectangular = new Exam[nrow, ncolumn];
        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                rectangular[i, j] = new Exam();
            }
        }

        Exam[][] jagged = new Exam[nrow][];
        for (int i = 0; i < nrow; i++)
        {
            jagged[i] = new Exam[ncolumn];
            for (int j = 0; j < ncolumn; j++)
            {
                jagged[i][j] = new Exam();
            }
        }

        // Повтор проходов нужен, чтобы время было измеримо на небольших массивах.
        int repeats = Math.Max(1, 10_000_000 / Math.Max(1, total));

        int startTime = Environment.TickCount;
        for (int r = 0; r < repeats; r++)
        {
            for (int i = 0; i < oneDimensional.Length; i++)
            {
                oneDimensional[i].Mark = 5;
            }
        }

        int oneDimensionalTime = Environment.TickCount - startTime;

        startTime = Environment.TickCount;
        for (int r = 0; r < repeats; r++)
        {
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    rectangular[i, j].Mark = 5;
                }
            }
        }

        int rectangularTime = Environment.TickCount - startTime;

        startTime = Environment.TickCount;
        for (int r = 0; r < repeats; r++)
        {
            for (int i = 0; i < jagged.Length; i++)
            {
                for (int j = 0; j < jagged[i].Length; j++)
                {
                    jagged[i][j].Mark = 5;
                }
            }
        }

        int jaggedTime = Environment.TickCount - startTime;

        Console.WriteLine();
        Console.WriteLine("Результаты сравнения:");
        Console.WriteLine($"nrow: {nrow}");
        Console.WriteLine($"ncolumn: {ncolumn}");
        Console.WriteLine($"Одномерный массив:              {oneDimensionalTime} мс");
        Console.WriteLine($"Двумерный прямоугольный массив: {rectangularTime} мс");
        Console.WriteLine($"Двумерный ступенчатый массив:   {jaggedTime} мс");
    }
}
