using System;

namespace PracticeWork3.Task2
{
    public class Organization
    {
        public string Name { get; set; }
        public string Address { get; set; }

        public void DisplayInfo(string name, string address)
        {
            Name = name;
            Address = address;
            Console.WriteLine($"Назва: {Name}, Адреса: {Address}");
        }

        public void DisplayInfo(string name, string address, string manager)
        {
            Name = name;
            Address = address;
            Console.WriteLine($"Назва: {Name}, Адреса: {Address}, Керівник: {manager}");
        }
    }
}