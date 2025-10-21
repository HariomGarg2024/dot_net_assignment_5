//Q4.Banking Scenario — InsufficientBalanceException 
//Simulate withdrawal: if withdrawal > balance, throw custom InsufficientBalanceException;
//otherwise print remaining balance.


using System;
public class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message)
    {
    }
}

public class Program
{
    public static void WithDraw()
    {
        double balance = 5000;

        try
        {
            Console.Write("Enter amount to withdraw: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (amount > balance)
                throw new InsufficientBalanceException("Insufficient balance for this withdrawal.");

            balance -= amount;
            Console.WriteLine("Withdrawal successful! Remaining balance is: " + balance);
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine("Error: " + ex.Message);

        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid numeric amount.");
        }
    }

    public static void Main(string[] args)
    {
        WithDraw();
    }
}
