using System;

/// <summary>
/// Форма обучения.
/// </summary>
enum Education
{
    Specialist,
    Bachelor,
    SecondEducation
}

namespace teamwork
{
    /// <summary>
    /// Студент: персональные данные, форма обучения, группа и список экзаменов.
    /// </summary>
    internal class Student
    {
        private Person data;
        private Education education;
        private int groupNumber;
        private Exam[] exams = Array.Empty<Exam>();

        public Student(Person data, Education education, int groupNumber)
        {
            this.data = data ?? new Person();
            this.education = education;
            this.groupNumber = groupNumber;
        }

        public Student()
            : this(new Person(), Education.Specialist, 0)
        {
        }

        public Person Data
        {
            get => data;
            set => data = value;
        }

        public Education Education
        {
            get => education;
            set => education = value;
        }

        public int GroupNumber
        {
            get => groupNumber;
            set => groupNumber = value;
        }

        public Exam[] Exams
        {
            get => exams;
            set => exams = value;
        }

        /// <summary>Средний балл всех сданных экзаменов (0, если экзаменов нет).</summary>
        public double GetAvg
        {
            get
            {
                if (exams == null || exams.Length == 0)
                {
                    return 0;
                }

                double sum = 0;
                int count = 0;
                foreach (Exam exam in exams)
                {
                    if (exam == null)
                    {
                        continue;
                    }

                    sum += exam.Mark;
                    count++;
                }

                return count == 0 ? 0 : sum / count;
            }
        }

        /// <summary>Подходит ли студенту указанная форма обучения.</summary>
        public bool this[Education index] => education == index;

        /// <summary>Добавить один или несколько экзаменов.</summary>
        public void AddExams(params Exam[] newExams)
        {
            if (newExams == null || newExams.Length == 0)
            {
                return;
            }

            exams ??= Array.Empty<Exam>();
            int oldLength = exams.Length;
            Array.Resize(ref exams, oldLength + newExams.Length);
            Array.Copy(newExams, 0, exams, oldLength, newExams.Length);
        }

        public override string ToString()
        {
            return $"Данные: {data} | Образование: {education} | Номер группы: {groupNumber} | " +
                   $"Экзамены: {string.Join<Exam>(" | ", exams ?? Array.Empty<Exam>())}";
        }

        public virtual string ToShortString()
        {
            return $"Данные: {data} | Образование: {education} | Номер группы: {groupNumber} | " +
                   $"Средний балл: {GetAvg:0.##}";
        }
    }
}
