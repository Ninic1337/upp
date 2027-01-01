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
    internal class Student : Person, IEnumerable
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
            set
            {
                if (value <= 100 || value > 599)
                {
                    throw new ArgumentException("Номер группы должен быть от 101 до 599");
                }
                groupNumber = value;
            }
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

        public IEnumerable GetAll()
        {
            foreach (Test test in tests)
            {
                yield return test;
            }

            foreach (Exam exam in exams)
            {
                yield return exam;
            }
        }

        public IEnumerable GetExamsWithMark(int mark)
        {
            foreach (Exam exam in exams)
            {
                if (exam.Mark > mark)
                {
                    yield return exam;
                }
            }
        }

        public IEnumerator GetEnumerator()
        {
            return new StudentEnumerator(this);
        }

        public IEnumerable GetPassedTestsAndExams()
        {
            foreach (Test test in tests)
            {
                if (test.IsPassed)
                {
                    yield return test;
                }
            }

            foreach (Exam exam in exams)
            {
                if (exam.Mark > 2)
                {
                    yield return exam;
                }
            }
        }

        public IEnumerable GetPassedTestsWithExam()
        {
            foreach (Test test in tests)
            {
                if (!test.IsPassed)
                {
                    continue;
                }

                foreach (Exam exam in exams)
                {
                    if (exam.LessonName == test.LessonName && exam.Mark > 2)
                    {
                        yield return test;
                        break;
                    }
                }
            }
        }
    }

    internal class StudentEnumerator : IEnumerator
    {
        private ArrayList subjects = new ArrayList();
        private int position = -1;

        public StudentEnumerator(Student student)
        {
            foreach (Exam exam in student.Exams)
            {
                foreach (Test test in student.Tests)
                {
                    if (exam.LessonName == test.LessonName && !subjects.Contains(exam.LessonName))
                    {
                        subjects.Add(exam.LessonName);
                    }
                }
            }
        }

        public object Current
        {
            get
            {
                if (position < 0 || position >= subjects.Count)
                {
                    throw new InvalidOperationException();
                }
                return subjects[position];
            }
        }

        public bool MoveNext()
        {
            position++;
            return position < subjects.Count;
        }

        public void Reset()
        {
            position = -1;
        }
    }
}