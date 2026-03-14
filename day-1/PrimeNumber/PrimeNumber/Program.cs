namespace PrimeNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number to check: ");
            int input = Convert.ToInt32(Console.ReadLine());
            if (input <= 1)
            {
                Console.WriteLine("Enter a valid number to check");
                return;
            }
            bool isPrime = true; 
            for ( int i = 2;i < input; i++)
            {
                if(input % i == 0) {
                    isPrime = false;
                    break;
                }
            }

            if(isPrime)
            {
                Console.WriteLine($"{input} is a prime number");
            }
            else
            {
                Console.WriteLine($"{input} is not a prime number");
            }

                        
        }
    }
}
