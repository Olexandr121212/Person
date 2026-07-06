using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Person
{
    internal class Teacher : Person
    {
        public string Subject { get; set; }
        public Teacher(string name, string subject) : base(name) { Subject = subject; }

        public override void ShowInfo() => Console.WriteLine($"Викладач: {Name}, Предмет: {Subject}");
    }
}
