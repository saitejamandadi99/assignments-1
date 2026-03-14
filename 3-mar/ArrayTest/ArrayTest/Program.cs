namespace ArrayTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] array = new string[5] {"monocept", "hyderabad", "telangana", "india", "gachibowli" };

            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine($"{i}th element of array is {array[i]}");
            }

            foreach(string element in array)
            {
                Console.WriteLine($"element of array is {element}");
            }


        }
    }
}
