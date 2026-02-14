
// Write a C# program to demonstrate class and object using a Student class.

using System;
namespace Task1
{
    class Person
    {
        public string name { get; set; }
        public int age { get; set; }
        public string phoneNumber { get; set; }


        public Person(string name, int age, string phoneNumber)
        {
            this.name = name;
            this.age = age;
            this.phoneNumber = phoneNumber;

        }

        public void DisplayPersonData() 
        {
            Console.WriteLine($"Name : {name} \nAge : {age} \nPhone Number : {phoneNumber}");
        
        }

    }
    class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person("Anas", 20, "03166090957");
            p.DisplayPersonData();

        }
    }
}