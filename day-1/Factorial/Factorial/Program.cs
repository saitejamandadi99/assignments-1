namespace Factorial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int input = Convert.ToInt32(Console.ReadLine());
            int factorial_sum = 1;
            for (int i = 1; i<= input; i++)
            {
                factorial_sum *= i;
            }

            Console.WriteLine($"Factorial of {input} is {factorial_sum}");
        }
    }
}
