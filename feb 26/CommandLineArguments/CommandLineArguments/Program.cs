namespace CommandLineArguments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"length of the args: {args.Length}");
            if (args[0].Equals("TEST"))
            {
                Console.WriteLine($"connected to the Test db");
                return;
            }
            Console.WriteLine($"Connnected to the live db");
        }
    }
}
