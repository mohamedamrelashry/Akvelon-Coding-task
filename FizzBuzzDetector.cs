using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace Akvelon_Coding_task
{
    public sealed class FizzBuzzDetector
    {
        public const int minLength = 7;
        public const int maxLength = 100;
        private const string Fizz = "Fizz";
        private const string Buzz = "Buzz";
        private const string fizzBuzz = "FizzBuzz";



        public Result getOverlappings(string input)
        {
            Validate(input);

            StringBuilder output = new StringBuilder();

            int wordPosition = 0;
            int fizzCount = 0;
            int buzzCount = 0;
            int fizzBuzzCount = 0;

            int i = 0;
            int inputLength = getLength(input);
            while (i < inputLength)
            {       
                if (IsLetterOrDigit(input[i]))
                {
                    int start = i;

                    
                    while ((i < inputLength && (IsLetterOrDigit(input[i]) ||
                            (input[i] == '\'' && i > start && i + 1 < inputLength && IsLetterOrDigit(input[i - 1]) &&  IsLetterOrDigit(input[i + 1])))))
                    {
                        i++;
                    }

                    wordPosition++;

                    if (wordPosition % 15 == 0)
                    {
                        output.Append("FizzBuzz");
                        fizzBuzzCount++;
                    }
                    else if (wordPosition % 3 == 0)
                    {
                        output.Append("Fizz");
                        fizzCount++;
                    }
                    else if (wordPosition % 5 == 0)
                    {
                        output.Append("Buzz");
                        buzzCount++;
                    }
                    else
                    {
                        output.Append(ExtractWord(input, start, i));
                    }
                }
                else
                {

                    output.Append(input[i]);
                    i++;
                }
            }

            return new Result
            {
                outputString = output.ToString(),
                fizzCount = fizzCount,
                buzzCount = buzzCount,
                fizzBuzzCount = fizzBuzzCount
            };
        }


        private static void Validate(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
            }

            if (input.Length < minLength || input.Length > maxLength)
            {
                throw new ArgumentException(
                    $"Input length must be between {minLength} and {maxLength} characters.");
            }
        }
        private static int getLength(string input) {
            int i = 0;
            foreach (char x in input) {
                i++; 
            }
            return i; 
        }
        private static bool IsLetterOrDigit(char c)
        {
            return (c >= 'A' && c <= 'Z') ||
                   (c >= 'a' && c <= 'z') ||
                   (c >= '0' && c <= '9');
        }
        private static string ConvertToString(StringBuilder word)
        {
            string result = "";

            for (int i = 0; i < word.Length; i++)
            {
                result += word[i];
            }

            return result;
        }
        private static string ExtractWord(string input, int start, int end)
        {
            StringBuilder word = new StringBuilder();

            for (int j = start; j < end; j++)
            {
                word.Append(input[j]);
            }

            return ConvertToString(word);
        }
    }
}
