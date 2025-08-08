using System;

namespace OOPCalculator
{
    public class Calculator
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;

        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Cannot divide by zero!");
            return a / b;
        }

        public double Percentage(double total, double percent)
        {
            return (total * percent) / 100;
        }

        public string EvenOrOdd(int number)
        {
            return number % 2 == 0 ? "Even" : "Odd";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            Console.WriteLine("Choose an operation:");
            Console.WriteLine("a - Addition (+)");
            Console.WriteLine("b - Subtraction (-)");
            Console.WriteLine("c - Multiplication (*)");
            Console.WriteLine("d - Division (/)");
            Console.WriteLine("e - Percentage (%)");
            Console.WriteLine("f - Even or Odd");

            try
            {
                char choice;
                Console.Write("\nEnter your choice (a-f): ");
                while (true)
                {
                    string? input = Console.ReadLine()?.ToLower();
                    if (!string.IsNullOrEmpty(input) && "abcdef".Contains(input))
                    {
                        choice = input[0];
                        break;
                    }
                    Console.Write(" Invalid input. Enter your choice (a-f): ");
                }

                switch (choice)
                {
                    case 'a':
                        {
                            double a = GetDouble("Enter first number: ");
                            double b = GetDouble("Enter second number: ");
                            Console.WriteLine($"Result: {calc.Add(a, b)}");
                            break;
                        }
                    case 'b':
                        {
                            double a = GetDouble("Enter first number: ");
                            double b = GetDouble("Enter second number: ");
                            Console.WriteLine($"Result: {calc.Subtract(a, b)}");
                            break;
                        }
                    case 'c':
                        {
                            double a = GetDouble("Enter first number: ");
                            double b = GetDouble("Enter second number: ");
                            Console.WriteLine($"Result: {calc.Multiply(a, b)}");
                            break;
                        }
                    case 'd':
                        {
                            double a = GetDouble("Enter dividend: ");
                            double b = GetDouble("Enter divisor: ");
                            Console.WriteLine($"Result: {calc.Divide(a, b)}");
                            break;
                        }
                    case 'e':
                        {
                            double total = GetDouble("Enter total value: ");
                            double percent = GetDouble("Enter percentage: ");
                            Console.WriteLine($"Result: {calc.Percentage(total, percent)}");
                            break;
                        }
                    case 'f':
                        {
                            int number = GetInt("Enter a number: ");
                            Console.WriteLine($"Result: {calc.EvenOrOdd(number)}");
                            break;
                        }
                    default:
                        Console.WriteLine(" Invalid choice. Please select between a-f.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine(" Invalid input. Please enter numbers only.");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($" Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Unexpected error: {ex.Message}");
            }

          
        }

        static double GetDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if (double.TryParse(input, out double result))
                {
                    return result;
                }
                Console.WriteLine(" Invalid input. Please enter a valid number.");
            }
        }

        static int GetInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int result))
                {
                    return result;
                }
                Console.WriteLine(" Invalid input. Please enter a valid integer.");
            }
        }
    }
}
