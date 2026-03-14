namespace LoopTest
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string name = "Saiteja Mandadi";
            int count = 0;
            while (count <= 5)
            {
                Console.WriteLine($"Name of the candidate is {name}");
                count++;
            }

            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine($"Name of the Person is {name}");
            }
        }
    }
}
