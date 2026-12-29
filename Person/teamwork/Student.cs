using System;
using System.Collections;

enum Education
{
    Specialist,
    Bachelor,
    SecondEducation
}

namespace teamwork
{
    internal class Student : Person
    {
        private Education education;
        private int groupNumber;
        private ArrayList tests;
        private ArrayList exams;

        public Student(Person data, Education education, int groupNumber)
            : base(data.Name, data.Surname, data.Date_born)
        {
            this.education = education;
            this.groupNumber = groupNumber;
            tests = new ArrayList();
            exams = new ArrayList();
        }

        public Student() : base()
        {
            education = Education.Specialist;
            groupNumber = 0;
            tests = new ArrayList();
            exams = new ArrayList();
        }

        public override object DeepCopy()
        {
            Student copy = new Student(Data, education, groupNumber);

            foreach (Exam exam in exams)
            {
                copy.Exams.Add(exam.DeepCopy());
            }

            foreach (Test test in tests)
            {
                copy.Tests.Add(new Test(test.LessonName, test.IsPassed));
            }

            return copy;
        }

        public Person Data
        {
            get => new Person(name, surname, dateBorn);
            set
            {
                name = value.Name;
                surname = value.Surname;
                dateBorn = value.Date_born;
            }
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

        public ArrayList Exams
        {
            get => exams;
            set => exams = value;
        }

        public ArrayList Tests
        {
            get => tests;
            set => tests = value;
        }

        public double GetAvg
        {
            get
            {
                if (exams.Count == 0)
                {
                    return 0;
                }

                double avg = 0;
                int kolvo = 0;

                foreach (Exam exam in exams)
                {
                    avg += exam.Mark;
                    kolvo++;
                }

                return avg / kolvo;
            }
        }

        public bool this[Education index] => education == index;
        public override bool Equals(object? obj)
        {
            if (obj is not Student other) return false;

            if (!base.Equals(other) ||
                education != other.education ||
                groupNumber != other.groupNumber ||
                exams.Count != other.exams.Count ||
                tests.Count != other.tests.Count)
            {
                return false;
            }

            for (int i = 0; i < exams.Count; i++)
            {
                if (!object.Equals(exams[i], other.exams[i]))
                    return false;
            }

            for (int i = 0; i < tests.Count; i++)
            {
                Test a = (Test)tests[i];
                Test b = (Test)other.tests[i];

                if (a.LessonName != b.LessonName || a.IsPassed != b.IsPassed)
                    return false;
            }

            return true;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), education,
                groupNumber, exams.Count, tests.Count);
        }

        public static bool operator ==(Student? a, Student? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Equals(b);
        }

        public static bool operator !=(Student? a, Student? b)
        {
            return !(a == b);
        }
        
        public void AddExams(params Exam[] newExams)
        {
            if (newExams == null || newExams.Length == 0)
            {
                return;
            }

            exams.AddRange(newExams);
        }

        public void AddTests(params Test[] newTests)
        {
            if (newTests == null || newTests.Length == 0)
            {
                return;
            }

            tests.AddRange(newTests);
        }

        public override string ToString()
        {
            string result = $"Студент: {base.ToString()}\n" +
                            $"Образование: {education}, Группа: {groupNumber}\n";

            result += "Экзамены:\n";

            foreach (Exam exam in exams)
            {
                result += exam.ToString() + "\n";
            }

            result += "Зачеты:\n";

            foreach (Test test in tests)
            {
                result += test.ToString() + "\n";
            }

            return result;
        }

        public override string ToShortString()
        {
            return $"Студент: {base.ToString()}\n" +
                   $"Образование: {education}, Группа: {groupNumber}\n" +
                   $"Средний балл: {GetAvg:F2}";
        }
    }
    
}