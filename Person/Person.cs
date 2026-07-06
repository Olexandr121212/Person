using System;
using System.Collections.Generic;
using System.Text;

namespace Person
{
    internal abstract class Person
    {
        public string Name { get; set; }
        public static int Count { get; private set; } = 0;

        protected Person(string name)
        {
            Name = name;
            Count++;
        }

        public abstract void ShowInfo();
    }
}
