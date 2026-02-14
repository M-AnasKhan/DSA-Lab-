// Write a C# program to demonstrate method overriding using virtual and override.

using System;
namespace OopRevision
{
    class Animal
    {
        public virtual void MakeSound()
        {

            Console.WriteLine("General Sound ....");
        }
    }
    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meeauu");
        }
    }
    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Dark");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Dog d = new Dog();
            d.MakeSound();
        }
    }

}