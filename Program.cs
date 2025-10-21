
using System;

public class DivisionHandler
        {
            public static void Main(string[] args)
            {
        try
        {
            Console.Write("Enter the numerator: ");
            int numerator = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the denominator: ");
            int denominator = Convert.ToInt32(Console.ReadLine());

            int result = numerator / denominator;
            Console.WriteLine($"The result of {numerator} / {denominator} is: {result}");
        }
        catch (DivideByZeroException)
        {

            Console.WriteLine("Division by zero is not allowed.");
        }
        finally
        {
            Console.WriteLine("Execution completed.");
                }
            }
        }