using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amgstrong
{
    public static class Company
    {
        public static string Name { get; set; }

        public static string Address { get; set; }

        public static string TagLine { get; set; }

        static Company()
        {
            Name = "Monocept";
            Address = "Hyderabad";
            TagLine = "we find unknown X vairable";
        }

        public static void DisplayCompanyName()
        {
            Console.WriteLine($"Name of the company is {Name}");
            Console.WriteLine($"Address of the company is {Address}");
            Console.WriteLine($"TagLine of the company is {TagLine}");
        }
    }


    public class Student
    {
        public static string Name { get; set; } //property static

        public static void DisplayName() //method static
        {
            Console.WriteLine($"name of the student: {Name}");
        }

        static Student() //constructor static
        {
            Name = "Saiteja";
        }
    }
}
