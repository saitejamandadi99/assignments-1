namespace PalindromeString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string to check: ");
            string value = Console.ReadLine();
            int length = value.Length - 1  ;
            for (int i = 0; i <= length; i++)
            {
                if (!value[i].Equals(value[length - i]))
                {
                    Console.WriteLine($"Given string {value} is not a palindrome");
                    return;
                }
            }
            Console.WriteLine($"Given string {value} is a palindrome");
        }
    }
}
