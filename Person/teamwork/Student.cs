using System;
enum Education
{
    Specialist,
    Bachelor,
    SecondEducation
}

namespace teamwork
{

    internal class Student: Person
    {
        private Person data;
        private Education education;
        private int groupNumber;
        private Exam[] exams;

        public Student(Person data, Education education, int groupNumber)
        {
            this.data = data;
            this.education = education;
            this.groupNumber = groupNumber;
            exams = new Exam[0];
        }

        public Student()
        {
            data = null;
            education = 0;
            groupNumber = 0;
            exams = new Exam[0];
        }
        public override object DeepCopy()
        {
            Student copy = new Student(this.Data, this.education, this.groupNumber);

            if (this.exams != null && this.exams.Length > 0)
            {
                Exam[] copiedExams = new Exam[this.exams.Length];
                for (int i = 0; i < this.exams.Length; i++)
                {
                    if (this.exams[i] != null)
                    {
                        copiedExams[i] = (Exam)this.exams[i].DeepCopy();
                    }
                }
                copy.Exams = copiedExams;
            }

            return copy;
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


        public double GetAvg
        {
            get
            {
                if(exams == null)
                {
                    return 0;
                }
                double avg = 0;
                int kolvo = 0;
                for(int i =0; i<exams.Length; i++)
                {
                    avg += exams[i].Mark;
                    kolvo++;
                }
                return avg / kolvo;
            }
        }

 
        public bool this[Education index] => education == index;
        
        public void AddExams(params Exam[] newExams)
        {
            if (newExams == null || newExams.Length == 0)
            {
                return;
            }
            int oldLength = exams.Length;
            Array.Resize(ref exams, oldLength + newExams.Length);
            Array.Copy(newExams, 0, exams, oldLength, newExams.Length);
        }

        public override string ToString()
        {
            return $"Студент: {data}\nОбразование: {education}, Группа: {groupNumber}\nЭкзамены: {string.Join<Exam>("; ", exams)}";
        }

        public virtual string ToShortString()
        {
            return $"Студент: {data}\nОбразование: {education}, Группа: {groupNumber}\nСредний балл: {GetAvg:F2}";
        }
    }
}
