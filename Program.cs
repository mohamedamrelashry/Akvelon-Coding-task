using System;
using System.Collections.Generic;
using System.Text;


namespace Akvelon_Coding_task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            string input = @"Mary had a little lamb Little lamb, little lamb Mary had a little lamb It's fleece was white as snow";

            Result result = detector.getOverlappings(input);

            Console.WriteLine("Output string:");
            Console.WriteLine(result.outputString);

            Console.WriteLine("\nFizz count: " + result.fizzCount);
            Console.WriteLine("Buzz count: " + result.buzzCount);
            Console.WriteLine("FizzBuzz count: " + result.fizzBuzzCount);
            Console.WriteLine("Total count: " + result.totalCount);
            ///
            FizzBuzzDetectorTests.RunAllTests();
            Console.ReadKey();

        }
    }
}
