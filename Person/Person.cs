using System;
using System.Collections.Generic;
using System.Text;

namespace Person
{
    internal class Person
    {
        public string Name { get; set; }
        public static int Count { get; private set; } = 0;

        public Person(string name)
        {
            Name = name;
            Count++;
        }

        public virtual void ShowInfo() => Console.WriteLine($"Особа: {Name}");
    }
}
