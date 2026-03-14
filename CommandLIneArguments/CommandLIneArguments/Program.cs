namespace CommandLineArguments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int count = args.Length;
            Console.WriteLine($"length of the args: {count}");
            int totalSum = 0;
            foreach (string value in args){
                totalSum += int.Parse(value);
            }
            Console.WriteLine($"sum of args: {totalSum}");
            int average = totalSum/count;
            Console.WriteLine($"Average of args: {average}");
            int max_element = 0;
            foreach (string value in args)
            {
               int element = int.Parse(value);
                if(element > max_element)
                {
                    max_element = element;
                }
            }
            Console.WriteLine($"Max Element in args: {max_element}");

            int min_element = int.Parse(args[0]);
            foreach (string value in args)
            {
                int element = int.Parse(value);
                if (element < min_element)
                {
                    min_element = element;
                }
            }

            Console.WriteLine($"Min Element in args: {min_element}");
        }
    }
}
