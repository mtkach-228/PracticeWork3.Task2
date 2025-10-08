using System;

namespace PracticeWork3.Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Organization org = new Organization();

            org.DisplayInfo("Компанія X", "Київ, вул. Хрещатик 1");
            org.DisplayInfo("Компанія Y", "Львів, вул. Свободи 5", "Іван Іванов");

            Console.ReadLine(); // Затримка консолі
        }
    }
}