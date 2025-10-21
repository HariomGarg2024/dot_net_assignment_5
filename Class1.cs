using System;

public class Class1
{
	public Class1()
	{
        //Q2.Multiple Catch Blocks
        //Read console input and convert to int. Handle FormatException, OverflowException, and a 
        //generic Exception, with distinct messages. 


        try
        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine()); // May throw exceptions

            Console.WriteLine("You entered: " + number);
        }
                catch (FormatException)
                {
            Console.WriteLine("Invalid input format. Please enter a valid integer.");
        }
                catch (OverflowException)
                {
            Console.WriteLine("Number too large or too small for an Int32.");
        }
                catch (Exception ex)
                {
            Console.WriteLine("An unexpected error occurred: " + ex.Message);
        }
                finally
                {
            Console.WriteLine("Execution completed.");
        }



    }
}
