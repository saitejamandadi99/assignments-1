namespace ReverseOfNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int input = Convert.ToInt32(Console.ReadLine());
            int reverse = 0;
            while (input > 0)
            {
                int remainder = input % 10;
                reverse = reverse * 10 + remainder;
                input /= 10;
            }

            Console.WriteLine(reverse);
        }
    }
}
