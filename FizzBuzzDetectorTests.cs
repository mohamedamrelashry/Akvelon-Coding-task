
using System;

namespace Akvelon_Coding_task
{
    public static class FizzBuzzDetectorTests
    {
        public static void RunAllTests()
        {
            TestFizzReplacement();
            TestBuzzReplacement();
            TestFizzBuzzReplacement();
            TestPunctuationAndWhitespace();
            TestInputValidation();

            Console.WriteLine("\nAll tests passed!");
        }

        // Test 1: Fizz replacement
        private static void TestFizzReplacement()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            Result result = detector.getOverlappings("one two three");

            if (result.outputString != "one two Fizz" ||
                result.fizzCount != 1)
            {
                throw new Exception("Fizz replacement test failed.");
            }

            Console.WriteLine("Test 1 passed: Fizz replacement");
        }

        // Test 2: Buzz replacement
        private static void TestBuzzReplacement()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            Result result = detector.getOverlappings("one two three four five");

            if (result.outputString != "one two Fizz four Buzz" ||
                result.buzzCount != 1)
            {
                throw new Exception("Buzz replacement test failed.");
            }

            Console.WriteLine("Test 2 passed: Buzz replacement");
        }

        // Test 3: FizzBuzz replacement
        private static void TestFizzBuzzReplacement()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            Result result = detector.getOverlappings(
                "a b c d e f g h i j k l m n o");

            if (result.fizzBuzzCount != 1 ||
                result.fizzCount != 4 ||
                result.buzzCount != 2)
            {
                throw new Exception("FizzBuzz replacement test failed.");
            }

            Console.WriteLine("Test 3 passed: FizzBuzz replacement");
        }

        // Test 4: Punctuation and whitespace
        private static void TestPunctuationAndWhitespace()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            Result result = detector.getOverlappings("one, two! three?");

            if (result.outputString != "one, two! Fizz?")
            {
                throw new Exception("Punctuation test failed.");
            }

            Console.WriteLine("Test 4 passed: Punctuation and whitespace");
        }

        // Test 5: Input validation
        private static void TestInputValidation()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            // Null input
            try
            {
                detector.getOverlappings(null);
                throw new Exception("Null input was not rejected.");
            }
            catch (ArgumentNullException)
            {
            }

            // Input shorter than 7 characters
            try
            {
                detector.getOverlappings("Hello");
                throw new Exception("Short input was not rejected.");
            }
            catch (ArgumentException ex) when (
                !(ex is ArgumentNullException))
            {
            }

            // Input longer than 100 characters
            try
            {
                detector.getOverlappings(new string('a', 101));
                throw new Exception("Long input was not rejected.");
            }
            catch (ArgumentException ex) when (
                !(ex is ArgumentNullException))
            {
            }

            Console.WriteLine("Test 5 passed: Input validation");
        }
    }
}
