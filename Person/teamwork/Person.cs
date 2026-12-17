using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teamwork
{
    internal class Person
    {
        private string name;
        private string surname;
        private DateTime date_born;
        public Person(string name, string surname, DateTime date_born)
        {
            this.name = name;
            this.surname = surname;
            this.date_born = date_born;
        }
        public Person()
        {
            name = null;
            surname = null;
            date_born = new DateTime(2000, 1, 1);
        }
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public string Surname
        {
            get
            {
                return surname;
            }
            set
            {
                surname = value;
            }
        }
        public DateTime Date_born
        {
            get
            {
                return date_born;
            }
            set
            {
                date_born = value;
            }
        }
        public int Date_bornGetSet
        {
            get
            {
                return date_born.Year;
            }
            set
            {
                date_born = new DateTime(value, date_born.Month, date_born.Day);
            }
        }
        public override string ToString()
        {
            return $"Имя: {Name} | Фамилия: {Surname} | Дата рождения: {Date_born}";
        }
        public virtual string ToShortString()
        {
            return $"Имя: {Name} | Фамилия: {Surname}";
        }
    }
}
