using System;

namespace teamwork
{
    internal class Test
    {
        public string LessonName { get; set; }
        public bool IsPassed { get; set; }

        public Test(string lessonName, bool isPassed)
        {
            LessonName = lessonName;
            IsPassed = isPassed;
        }

        public Test()
        {
            LessonName = string.Empty;
            IsPassed = false;
        }

        public override string ToString()
        {
            return $"Предмет: {LessonName} | Зачёт: {(IsPassed ? "Сдан" : "Не сдан")}";
        }
    }
}