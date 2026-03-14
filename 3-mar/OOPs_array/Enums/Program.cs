namespace Enums
{
    public enum Seasons
    {
        Summer, 
        Winter, 
        Rainy
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter a season to check its description");
            string userInput = Console.ReadLine();
            if(Enum.TryParse(userInput,true, out Seasons season)) //true for case-insenstive parsing
            {
                Console.WriteLine($"description of Season {season}");
            }
            switch (season)
            {
                case Seasons.Summer:
                    Console.WriteLine("Summer is the hottest season, days are long and nights are short");
                    break;
                case Seasons.Winter:
                    Console.WriteLine("Winter is the coldest season and wear woolen clothes to stay warm");
                    break;
                case Seasons.Rainy:
                    Console.WriteLine("Carry an umberella and raincoat with you to stay dry .");
                    break;
                default:
                    Console.WriteLine("Enter a valid season");
                    break;

            }
        }
    }
}
