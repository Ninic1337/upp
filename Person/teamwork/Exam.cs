using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teamwork
{
    internal class Exam
    {
        public string LessonName { get; set; }
        public int Mark {  get; set; }
        public DateTime  DateOfExam { get; set; }
        public Exam(string LessonName, int Mark, DateTime DateOfExam)
        {
            this.LessonName = LessonName;
            this.Mark = Mark;
            this.DateOfExam = DateOfExam;
        }
        public Exam()
        {
            LessonName = null;
            Mark = 0;
            DateOfExam = new DateTime(2000, 1, 1);
        }
        public override string ToString()
        {
            return $"Название предмета: {LessonName} | Оценка: {Mark} | Дата экзамена: {DateOfExam}";
        }
    }
}
