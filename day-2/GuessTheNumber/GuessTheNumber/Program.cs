
namespace GuessTheNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool playGame = true;
            Random random = new Random();
            while (playGame)
            {

                int number = random.Next(1, 101);
                Console.WriteLine(number);
                int attempts = 0;
                bool numberGuessedCorrectly = false;

                Console.WriteLine("Number Guess Game");

                while (!numberGuessedCorrectly)
                {
                    Console.WriteLine("Enter a number between 1 to 100 to guess: ");
                    int userInput = Convert.ToInt32(Console.ReadLine());
                    attempts++;
                    if (userInput > number)
                    {
                        Console.WriteLine("Sorry,Too High");
                    }
                    else if (userInput < number)
                    {
                        Console.WriteLine("Sorry,Too Low");
                    }
                    else
                    {
                        Console.WriteLine($"Correct guess! You guessed the number in {attempts} attempts.");
                        numberGuessedCorrectly = true;
                    }
                }
                Console.WriteLine("Do you want to play again(y/n)");
                string playAgain = Console.ReadLine();
                if ( playAgain.ToLower() != "y")
                {
                    playGame = false;
                }

            }

            Console.WriteLine("Thank you for playing");
            
        }
    }
}
