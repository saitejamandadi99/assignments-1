namespace Amgstrong
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int input = Convert.ToInt32(Console.ReadLine());
            int result = 0;
            int digits = input.ToString().Length;
            int temp = input;
            while (temp > 0)
            {
                int remainder = temp % 10;
                result = result + (int) Math.Pow(remainder, digits); //type conversion from double to int
                temp = temp / 10;
            }
            if (result == input)
            {
                Console.WriteLine($"{input} is an Armstrong number");
            }
            else
            {
                Console.WriteLine($"{input} is Not an Armstrong number");
            }

            Company.DisplayCompanyName();
            Console.WriteLine($"company name : {Company.Name}");
            Console.WriteLine($"Address: {Company.Address}");
            Console.WriteLine($"Tagline: {Company.TagLine}");

            Student.DisplayName();
            Console.WriteLine($"Name: {Student.Name}");
        }
    }
}
