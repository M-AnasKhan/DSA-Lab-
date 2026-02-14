//Write a C# program that shows encapsulation by using private data members with public methods.

using System;
namespace PracticeLab
{
    internal class Program
    {
        class Student
        {
            public string name { get; set; }
            private double salary;

            public Student() { }
            public Student(string name,double salary)
            {
                this.name = name;
                this.salary = salary;
            }
            public void setSalary(double Mysalary)
            {
                double salary = Mysalary;
            }
            public double getSalary()
            {
                return salary;
            }
            static void Main(string[] args)
            {
                Student s = new Student("Anas",100000.00);
                Console.WriteLine(s.name);
                Console.WriteLine(s.getSalary());
                


            }
        }
    }
}