using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Person
{
    internal class HeadOfDepartment : Teacher
    {
        public string DepartmentName { get; set; }
        public HeadOfDepartment(string name, string subject, string dept) : base(name, subject)
        {
            DepartmentName = dept;
        }

        public override void ShowInfo() => Console.WriteLine($"Зав. кафедрою: {Name}, Кафедра: {DepartmentName}");
    }
}
