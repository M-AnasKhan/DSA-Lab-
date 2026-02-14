// Write a C# program to demonstrate runtime polymorphism in C#.
using System;
using System.Globalization;
namespace OopRevision
{
    class Person
    {
        public string name { get; set; }
        public Person(string name)
        {
            this.name = name;
        }
        public virtual void printYourName()
        {
            Console.WriteLine($"I am {name} ,the software Engineer");
        }

    }
    class Student : Person

    {
        public Student(string name) : base(name) { }
        public override void printYourName()
        {
            Console.WriteLine($"I am {name} ,the Computer Scientist");
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student("Anas");
            student.printYourName();

        }
    }
}