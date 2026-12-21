using System;

namespace StudentInheritance
{
    class Person
    {
        public string Name;
        public int Age;
        public void Input()
        {
            Console.Write("Name: ");
            Name = Console.ReadLine();
            Console.Write("Age: ");
            Age = int.Parse(Console.ReadLine());
        }
    }

    class Student : Person
    {
        public int RollNo;
        public string Course;
        public void InputStudent()
        {
            Input();    // method of the base class
            Console.Write("Roll No: ");
            RollNo = int.Parse(Console.ReadLine());
            Console.Write("Course: ");
            Course = Console.ReadLine();
        }
        public void Display()
        {
            Console.WriteLine("\n--- Student Details ---");
            Console.WriteLine("Name: " + Name + "\nAge: " + Age);
            Console.WriteLine("Roll No: " + RollNo + "\nCourse: " + Course);
        }
    }

    class Program
    {
        static void Main()
        {
            Student s = new Student();
            s.InputStudent();
            s.Display();
            Console.ReadLine();
        }
    }
}
