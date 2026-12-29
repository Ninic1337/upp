using System;
namespace teamwork
{
    internal class Person: IDateAndCopy
    {
        protected string name;
        protected string surname;
        protected DateTime dateBorn;

        public Person(string name, string surname, DateTime dateBorn)
        {
            this.name = name;
            this.surname = surname;
            this.dateBorn = dateBorn;
        }

        public Person()
        {
            name = null;
            surname = null;
            Date_born = new DateTime(2000, 1, 1);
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
        public DateTime Date
        {
            get => dateBorn;
            set => dateBorn = value;
        }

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
        public override bool Equals(object?obj)
        {
            if(obj is not Person other) { return false; }
            return Name == other.Name && Surname == other.Surname && Date_born == other.Date_born;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Surname, Date_born);
        }
        public static bool operator ==(Person a, Person b)
        {
            if(ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return  false;
            return a.Equals(b);
        }
        public static bool operator !=(Person a, Person b)
        {
            return !(a == b); // ывыфвфыв
        }

        public virtual object DeepCopy()
        {
            return new  Person(Name, Surname, Date_born);
        }
    }
}
