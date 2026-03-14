using System.Net;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace OOPs_array
{

    public class Employee
    {
        public string NameEmp { get; set; }
        public string EmpGender { get; set; }

        public double EmpSalary { get; set; }

        public DateTime DateOfBirth { get; set; }

        public Employee(string name, string gender, double salary, DateTime datetime)
        {
            NameEmp = name;
            EmpGender = gender;
            EmpSalary = salary;
            DateOfBirth = datetime;

        }
        public void GetEmployee()
        {
            Console.WriteLine($"{"Name",-10}: {NameEmp}");
            Console.WriteLine($"{"Gender",-10}: {EmpGender}");
            Console.WriteLine($"{"DOB",-10}: {DateOfBirth.ToString("MM/dd/yyyy")}");
            Console.WriteLine($"{"Salary",-10}: {EmpSalary.ToString("C2")}");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            

            Employee[] employees = new Employee[3];
            employees[0] = new Employee("Saiteja", "M", 50000, new DateTime(2001, 10, 10));
            employees[1] = new Employee("John", "M", 50000, new DateTime(2003, 6, 10));
            employees[2] = new Employee("Sunny", "M", 10000, new DateTime(2005, 8, 10));




            foreach (Employee emp in employees)
            {
                emp.GetEmployee();
                Console.WriteLine("\n");
            }

            employees[0].NameEmp = "saiteja mandadi";

            string names = employees[0].NameEmp;
            Console.WriteLine(names);

            employees[0].GetEmployee();
        }

            
    }
}
