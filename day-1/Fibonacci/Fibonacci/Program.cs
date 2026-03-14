namespace Fibonacci
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 1;
            int b = 1;
            Console.Write(a+" ");
            Console.Write(b+" ");
            for(int i = 0;i<= 5; i++)
            {
                int temp = a + b;   
                a = b;
                b = temp;
                Console.Write(b+" ");
            }
        }
    }
}
