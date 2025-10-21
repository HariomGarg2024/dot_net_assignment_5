//Q5.Student Marks Validation
//Student class stores marks(0–100).If input outside range, throw InvalidMarksException. 
//Demonstrate validation and handling in Main(). 


using System;
public class InvalidMarksException : Exception
{
    public InvalidMarksException(string message) : base(message)
    {
    }
}
public class Student
{
    public int Marks { get; private set; }

    public void setMarks(int marks)
    {
        if (marks < 0 || marks > 100)
            throw new InvalidMarksException("Marks must be between 0 and 100.");

        Marks = marks;
    }
}

public class Program
{
    public static void validateMarks()
    {
        try
        {
            Console.Write("Enter student marks: ");

            int marks = Convert.ToInt32(Console.ReadLine());

            Student stu = new Student();
            stu.setMarks(marks);

            Console.WriteLine("Marks set successfully: " + stu.Marks);
        }
        catch (InvalidMarksException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    public static void ZeroDevision() { }
    public static void multiCatch() { }
    public static void CheckSalary() { }
    public static void withDraw() { }

    static void Main(string[] args)
    {
        ZeroDevision();
        multiCatch();
        CheckSalary();
        withDraw();
        validateMarks();
    }
}
