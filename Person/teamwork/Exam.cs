using System;

namespace teamwork
{
    
    internal class Exam: IDateAndCopy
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

        public DateTime Date
        {
            get
            {
                return DateOfExam;
            }
            set{
                DateOfExam = value;}
        }

        public virtual object DeepCopy()
        { 
            return new Exam(LessonName, Mark, DateOfExam);
        }
    }
}
