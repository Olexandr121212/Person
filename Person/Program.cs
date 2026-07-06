namespace Person
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Person[] people = {
                new Student("Олександр", "PV511"),
                new Teacher("Дмитро Генадійович", "С#"),
                new HeadOfDepartment("Іван Іванович", "C++", "Інформаційних технологій")
            };

            foreach (Person p in people)
                p.ShowInfo();

            Console.WriteLine($"\nВсього об'єктів типу Person та нащадків створено: {Person.Count}");
        }
    }
}
