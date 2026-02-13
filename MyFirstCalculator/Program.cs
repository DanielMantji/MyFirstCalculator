
using System;

namespace MyFirstCalculator;


   class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to My First Calculator!");
            while (true)
            {
                Console.WriteLine("\nPlease enter the first number (or type 'exit' to quit):");
                string input1 = Console.ReadLine();
                if (input1.ToLower() == "exit") break;
                Console.WriteLine("Please enter the second number:");
                string input2 = Console.ReadLine();
                Console.WriteLine("Please enter the operation (+, -, *, /):");
                string operation = Console.ReadLine();
                try
                {
                    double num1 = Convert.ToDouble(input1);
                    double num2 = Convert.ToDouble(input2);
                    double result = 0;
                    switch (operation)
                    {
                        case "+":
                            result = num1 + num2;
                            break;
                        case "-":
                            result = num1 - num2;
                            break;
                        case "*":
                            result = num1 * num2;
                            break;
                        case "/":
                            if (num2 != 0)
                                result = num1 / num2;
                            else
                                Console.WriteLine("Error: Division by zero is not allowed.");
                            break;
                        default:
                            Console.WriteLine("Invalid operation. Please try again.");
                            continue;
                    }
                    Console.WriteLine($"The result of {num1} {operation} {num2} is: {result}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter numeric values.");
                }
            }
            Console.WriteLine("Thank you for using My First Calculator! Goodbye!");
        }
    }
