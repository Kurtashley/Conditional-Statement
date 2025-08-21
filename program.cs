using System;

class Program
{
    static void Main(string[] args)
    {
        // PRACTICE 1 
        Console.WriteLine("Practice 1");
        int number1 = 8;
        if (number1 % 2 == 0)
        {
            Console.WriteLine($"The number {number1} is even.");
        }
        Console.WriteLine();

        // PRACTICE 2
        Console.WriteLine("Practice 2");
        int number2 = -15;
        if (number2 >= 0)
        {
            Console.WriteLine($"The number {number2} is positive.");
        }
        else
        {
            Console.WriteLine($"The number {number2} is negative.");
        }
        Console.WriteLine();

        // PRACTICE 3
        Console.WriteLine("Practice 3");
        int age = 40;
        double income = 80000;

        if (age >= 25 && age <= 35 && income > 50000)
        {
            Console.WriteLine("Young Professional");
        }
        else if (age >= 36 && age <= 55 && income > 70000)
        {
            Console.WriteLine("Middle-Aged Professional");
        }
        else if (age >= 56 && income < 30000)
        {
            Console.WriteLine("Senior Citizen");
        }
        else
        {
            Console.WriteLine("Other");
        }
        Console.WriteLine();

        // PRACTICE 4
        Console.WriteLine("Practice 4");
        int score = 50;
        string result = (score >= 50) ? "Passed" : "Failed";
        Console.WriteLine(result);
        Console.WriteLine();

        // PRACTICE 5
        Console.WriteLine("Practice 5");
        Console.Write("Enter radius of the circle: ");
        double radius = Convert.ToDouble(Console.ReadLine());

        Console.Write("Choose option (A=Area, P=Perimeter, X=Exit): ");
        char choice = Convert.ToChar(Console.ReadLine().ToUpper());

        switch (choice)
        {
            case 'A':
                double area = Math.PI * radius * radius;
                Console.WriteLine($"Area of circle = {area:F2}");
                break;
            case 'P':
                double perimeter = 2 * Math.PI * radius;
                Console.WriteLine($"Perimeter of circle = {perimeter:F2}");
                break;
            case 'X':
                Console.WriteLine("Exiting program...");
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
}
