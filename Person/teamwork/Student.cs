using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


enum Education {
    Specialist, Bacehelor, SecondEducation
}

namespace teamwork {
    internal class Student {
        private Person data;
        private Education education;
        private int number;
        //private Exam[] exams;

        public Student(Person data, Education education, int number) {
            this .data = data;
            this .education = education;
            this .number = number;
        }

        public Student() {
            data = null;
            education = 0;
            number = 0;
        }
        public Person Data
        {
            get
            {
                return data;
            }
        }
        public Education Education
        {
            get
            {
                return education;
            }
        }
        public int Number
        {
            get
            {
                return number;
            }
        }
    }
}
