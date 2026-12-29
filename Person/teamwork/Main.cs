﻿﻿using System;
using teamwork;

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student(new Person("Иван", "Иванов", new DateTime(2004, 5, 12)), Education.Bachelor, 41);

        Console.WriteLine("1. Краткие данные (ToShortString):");
        Console.WriteLine(student.ToShortString());
        Console.WriteLine();

        Console.WriteLine("2. Индексатор:");
        Console.WriteLine($"Specialist:      {student[Education.Specialist]}");
        Console.WriteLine($"Bachelor:        {student[Education.Bachelor]}");
        Console.WriteLine($"SecondEducation: {student[Education.SecondEducation]}");
        Console.WriteLine();

        student.Data = new Person("Мария", "Петрова", new DateTime(2003, 11, 3));
        student.Education = Education.SecondEducation;
        student.GroupNumber = 32;
        //student.Exams = new Exam[] { new Exam("Математика", 5, new DateTime(2025, 6, 10)) };

        Console.WriteLine("3. После изменения свойств (ToString):");
        Console.WriteLine(student.ToString());
        Console.WriteLine();

        student.AddExams(new Exam("Физика", 4, new DateTime(2025, 6, 12)), new Exam("Информатика", 5, new DateTime(2025, 6, 14)));

        Console.WriteLine("4. После AddExams (ToString):");
        Console.WriteLine(student.ToString());
        Console.WriteLine();

        Console.WriteLine("5. Сравнение массивов");
        Console.Write("Введите количество строк: ");
        int stroki = int.Parse(Console.ReadLine());

        Console.Write("Введите количество столбцов: ");
        int stolbcy = int.Parse(Console.ReadLine());

        Exam[] odnomerniy = new Exam[stroki * stolbcy];
        Exam[,] dvumerniy = new Exam[stroki, stolbcy];
        Exam[][] stupenchatiy = new Exam[stroki][];

        for (int i = 0; i < odnomerniy.Length; i++)
        {
            odnomerniy[i] = new Exam();
        }

        for (int i = 0; i < stroki; i++)
        {
            stupenchatiy[i] = new Exam[stolbcy];
            for (int j = 0; j < stolbcy; j++)
            {
                dvumerniy[i, j] = new Exam();
                stupenchatiy[i][j] = new Exam();
            }
        }

        int povtori = Math.Max(1, 10_000_000 / Math.Max(1, stroki * stolbcy));

        int vremya1 = Environment.TickCount;
        for (int p = 0; p < povtori; p++)
        {
            for (int i = 0; i < odnomerniy.Length; i++)
            {
                odnomerniy[i].Mark = 5;
            }
        }
        vremya1 = Environment.TickCount - vremya1;

        int vremya2 = Environment.TickCount;
        for (int p = 0; p < povtori; p++)
        {
            for (int i = 0; i < stroki; i++)
            {
                for (int j = 0; j < stolbcy; j++)
                {
                    dvumerniy[i, j].Mark = 5;
                }
            }
        }
        vremya2 = Environment.TickCount - vremya2;

        int vremya3 = Environment.TickCount;
        for (int p = 0; p < povtori; p++)
        {
            for (int i = 0; i < stroki; i++)
            {
                for (int j = 0; j < stolbcy; j++)
                {
                    stupenchatiy[i][j].Mark = 5;
                }
            }
        }
        vremya3 = Environment.TickCount - vremya3;

        Console.WriteLine($"\nРезультаты ({stroki}x{stolbcy}):");
        Console.WriteLine($"Одномерный:    {vremya1} мс");
        Console.WriteLine($"Прямоугольный: {vremya2} мс");
        Console.WriteLine($"Ступенчатый:   {vremya3} мс");
    }
}