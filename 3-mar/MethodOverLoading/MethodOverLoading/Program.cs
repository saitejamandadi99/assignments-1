using System.Data;

namespace MethodOverLoading
{
    internal class Program
    {
        public class Calculator
        {
            //having same method name with different parameters(type, number, order) is called method overloading
            public int Add(int a,  int b)
            {
                Console.WriteLine("method 1 ");
                return a + b;
            }
            public double Add(double a, double b)
            {
                Console.WriteLine("method 2 ");
                return a + b;
            }
            public int Add(int a, int b , int c)
            {
                Console.WriteLine("method 3 ");
                return a + b + c;
            }
        }
        static void Main(string[] args)
        {
            

            Console.WriteLine("Hello, World!");
            Calculator c1 = new Calculator();

            Console.WriteLine(c1.Add(10, 20));
            Console.WriteLine(c1.Add(10.2, 20.3));
            Console.WriteLine(c1.Add(10, 20,30));
        }
    }
}
