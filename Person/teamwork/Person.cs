using System;

namespace teamwork
{
    /// <summary>
    /// Человек: имя, фамилия и дата рождения.
    /// </summary>
    internal class Person
    {
        private string name;
        private string surname;
        private DateTime dateBorn;

        public Person(string name, string surname, DateTime dateBorn)
        {
            this.name = name;
            this.surname = surname;
            this.dateBorn = dateBorn;
        }

        public Person()
            : this(string.Empty, string.Empty, new DateTime(2000, 1, 1))
        {
        }

        public string Name
        {
            get => name;
            set => name = value;
        }

        public string Surname
        {
            get => surname;
            set => surname = value;
        }

        public DateTime Date_born
        {
            get => dateBorn;
            set => dateBorn = value;
        }

        /// <summary>Год рождения: можно читать и менять отдельно от полной даты.</summary>
        public int Date_bornGetSet
        {
            get => dateBorn.Year;
            set => dateBorn = new DateTime(value, dateBorn.Month, dateBorn.Day);
        }

        public override string ToString()
        {
            return $"Имя: {Name} | Фамилия: {Surname} | Дата рождения: {Date_born:dd.MM.yyyy}";
        }

        public virtual string ToShortString()
        {
            return $"Имя: {Name} | Фамилия: {Surname}";
        }
    }
}
