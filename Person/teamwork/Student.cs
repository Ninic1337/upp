using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


enum Education
{
    Specialist, Bachelor, SecondEducation
}

namespace teamwork
{
    internal class Student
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
        public Person Data
        {
            get
            {
                return data;
            }
            set
            {
                data = value;
            }
        }
        public Education Education
        {
            get
            {
                return education;
            }
            set
            {
                education = value;
            }
        }
        public int GroupNumber
        {
            get
            {
                return groupNumber;
            }
            set
            {
                groupNumber = value;
            }
        }
        public Exam[] Exams
        {
            get
            {
                return exams;
            }
            set
            {
                exams = value;
            }
        }
        public double GetAvg
        {
            get
            {
                if (exams == null)
                {
                    return 0;
                }
                double avg = 0;
                int kolvo = 0;
                for (int i = 0; i < exams.Length; i++)
                {
                    avg += exams[i].Mark;
                    kolvo++;
                }
                return avg / kolvo;
            }
        }
        public bool this[Education index]
        {
            get
            {
                if (education == index)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public void AddExams(params Exam[] newExams)
        {
            if (newExams == null || newExams.Length == 0)
            {
                return;
            }
            else
            {
                int oldLength = exams.Length;
                Array.Resize(ref exams, oldLength + newExams.Length);
                Array.Copy(newExams, 0, exams, oldLength, newExams.Length);
            }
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