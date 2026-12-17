using System;

namespace teamwork
{
    /// <summary>
    /// Экзамен: предмет, оценка и дата сдачи.
    /// </summary>
    internal class Exam
    {
        public string LessonName { get; set; }
        public int Mark { get; set; }
        public DateTime DateOfExam { get; set; }

        public Exam(string lessonName, int mark, DateTime dateOfExam)
        {
            LessonName = lessonName;
            Mark = mark;
            DateOfExam = dateOfExam;
        }

        public Exam()
            : this(string.Empty, 0, new DateTime(2000, 1, 1))
        {
        }

        public override string ToString()
        {
            return $"Название предмета: {LessonName} | Оценка: {Mark} | Дата экзамена: {DateOfExam:dd.MM.yyyy}";
        }
    }
}
