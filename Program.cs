using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lr1
{

    class Person
    {
        public string name;
        public int age;
        public Person()
        {
            name = "неизвестно";
            age = 0;
        }

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
        public void DisplayInfo()
        {
            Console.WriteLine("Персона: {0}, Возраст: {1}", name, age);
        }
    }
    class Prep : Person
    {
        public string pred;
        public int money;
        public Prep() : base()
        {
            pred = "не указан";
            money = 0;
        }

        public Prep(string name, int age, string pred, int money)
            : base(name, age)
        {
            this.pred = pred;
            this.money = money;
        }
        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Кафедра: {0}, Зарплата: {1}", pred, money);
        }
    }
    class Student : Person
    {
        public int kurs;
        public int money;
        public Student()
        {
            kurs = 0;
            money = 0;
        }

        public Student(string name, int age, int kurs, int money)
            : base(name, age)
        {
            this.kurs = kurs;
            this.money = money;
        }
        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Курс: {0}, Стипендия: {1}", kurs, money);
        }
    }
    class Zav_caf : Prep
    {
        public int Data_nazn;
        public Zav_caf() : base()
        {
            Data_nazn = 0;
        }

        public Zav_caf(string name, int age, string pred, int money, int Data_nazn)
            : base(name, age, pred, money)
        {
            this.Data_nazn = Data_nazn;
        }
        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Год назначения: {0}", Data_nazn);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person("Михаил Андреев", 35);
            Prep prep = new Prep("Петр Петров", 38, "Кафедра математики", 40000);
            Student student = new Student("Матвей Егоров", 20, 3, 2500);
            Zav_caf zav_caf = new Zav_caf("Иван Петров", 42, "Кафедра информатики", 65000, 2021);

            Console.WriteLine("\n1. Персона:");
            person.DisplayInfo();

            Console.WriteLine("\n2. Преподаватель:");
            prep.DisplayInfo();

            Console.WriteLine("\n3. Студент:");
            student.DisplayInfo();

            Console.WriteLine("\n4. Заведующий кафедрой:");
            zav_caf.DisplayInfo();
        }
    }
}