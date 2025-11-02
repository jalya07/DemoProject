using System;
using System.Drawing;
using System.Xml.Linq;

namespace DemoMiniProject1
{
	public class Student
	{
        private int _id;
        private int _counteers;

        public int Id
        {
            get
            {
                if (_id == 0)
                {
                    _counteers++;
                    _id = _counteers;
                }
                return _id;
            }
        }

        public object point { get; private set; }
        public object surname { get; private set; }
        public object name { get; private set; }
        public object id { get; private set; }

        public string Name;
        public string Surname;
        public int age;
        public double Point;

		
        public Student(string name, string surname, double point)
        {
            Name = name;
            Surname = surname;
            this.Point = point;
        }

        public Student(string name, string surname, int age, double point)
        {
            this.Name = name;
            this.Surname = surname;
            this.age = age;
            this.Point = point;
        }

        public static bool operator >(Student a, Student b)
        {
            if(a.Point>b.Point)
                return true;
            else
                return false ;
        }
        public static bool operator <(Student a, Student b)
        {
            if (a.Point < b.Point)
                return true;
            else
                return false;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Id-{id},Name-{name},Surname-{surname},Age-{age},Point-{point}");
        }
    }
}

