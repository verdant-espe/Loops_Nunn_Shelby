namespace Loops_Nunn_Shelby
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Asks user to enter a sentence
            Console.WriteLine("Enter a sentence:");

            // Receives the user's input
            string response = Console.ReadLine();

            // Tells the user how many spaces are in the sentence they entered
            Console.WriteLine($"The sentence, \"{response}\" has {CountNumberOfSpaces(response)} spaces in it.");

            // Asks the user to enter a whole number
            Console.WriteLine("Enter a whole number");

            // Receives the user's input
            string response2 = Console.ReadLine();

            //Tells the user the sum of their whole number
            Console.WriteLine($"The sum of the digits in {response2} is {SumOfDigits(response2)}");
        }

        // Creates an int parameter
        static int CountNumberOfSpaces(string sentence)
        {
            // Initializes the variable
            int numberOfSpaces = 0;

            // Loops through the amount of spaces the sentence has
            foreach(char character in sentence)
            {
                // Determines if there is a space within the sentence
                if(character == ' ')
                {
                   // Gets the number of spaces in the sentence
                    numberOfSpaces++;
                }
            }
            // Returns the number of spaces
            return numberOfSpaces;
        }

        static int SumOfDigits(string number)
        {
            // Initializes the variable
            int sum = 0;

            // Loops through the sum of the digit
            foreach(char digit in number)
            {
                // Gets the numeric value of a character
                sum += (int)Char.GetNumericValue(digit);
            }
            // Returns the sum of the whole number
            return sum;
        }
    }
}
