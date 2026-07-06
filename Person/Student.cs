using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Person
{
    internal class Student : Person
    {
        public string Group { get; set; }
        public Student(string name, string group) : base(name)
        {
            Group = group;
        }

        public override void ShowInfo() => Console.WriteLine($"Студент: {Name}, Група: {Group}");
    }
}
