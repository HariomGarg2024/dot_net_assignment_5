//Q3.Custom Exception — NegativeSalaryException 
//Define NegativeSalaryException : Exception.If entered salary < 0, throw it and handle with a 
//clear error message.

using System;
public class NegativeSalaryException : Exception
{
    public NegativeSalaryException(string message) : base(message)
    {
    }
}

public class Program
{
    public static void CheckSalary()
    {
        try
        {
            Console.Write("Enter salary: ");
double salary = Convert.ToDouble(Console.ReadLine());

if (salary < 0)
    throw new NegativeSalaryException("Salary cannot be negative.");

Console.WriteLine("Salary is valid: " + salary);
        }
        catch (NegativeSalaryException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid numeric value.");
        }
    }

    public static void Main(string[] args)
    {
        CheckSalary();
    }
}

