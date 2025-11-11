//using System;

//class Operators
//{
//    public void Add(int a, int b)
//    {
//        Console.WriteLine("Sum: " + (a + b));
//    }

//    public void Subtract(int a, int b)
//    {
//        Console.WriteLine("Difference: " + (a - b));
//    }

//    public void Multiply(int a, int b)
//    {
//        Console.WriteLine("Product: " + (a * b));
//    }

//    public void Divide(int a, int b)
//    {
//        if (b != 0)
//            Console.WriteLine("Division Result: " + ((double)a / b));
//        else
//            Console.WriteLine("Error: Division by zero is not allowed.");
//    }
//    public void OddEvenFinder(int number)
//    {
//        string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
//        Console.WriteLine(result);
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        Operators op = new Operators();

//        op.Add(10, 5);
//        op.Subtract(10, 5);
//        op.Multiply(10, 5);
//        op.Divide(10, 5);
//        op.Divide(10, 0);

//        op.OddEvenFinder(10); 
//        op.OddEvenFinder(7);
//    }
//}


//using System;

//class NullOperations
//{
//    public void PerformNullChecks()
//    {
//        // 1️⃣ Declare a string variable and assign null to it
//        string username = null;

//        // 2️⃣ Check using Ternary Operator (? :)
//        string result = (username == null) ? "Username is not available" : username;
//        Console.WriteLine(result);

//        // 3️⃣ Check using Null-Coalescing Operator (??)
//        Console.WriteLine(username ?? "Username is not available (using ??)");

//        // 4️⃣ Use Null-Coalescing Assignment Operator (??=)
//        username ??= "DefaultUser"; // assigns only if username is currently null

//        // 5️⃣ Print the updated value of username
//        Console.WriteLine("Updated username: " + username);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        // Create object of NullOperations class
//        NullOperations nullOps = new NullOperations();

//        // Call the PerformNullChecks method
//        nullOps.PerformNullChecks();

//        Console.ReadLine(); // Keeps console open
//    }
//}


//using System;

//class Program
//{
//    static void Main()
//    {
//        // Ask user to input age
//        Console.Write("Enter your age: ");
//        int age = Convert.ToInt32(Console.ReadLine());

//        // Check age range and display output
//        if (age < 13)
//        {
//            Console.WriteLine("Child");
//        }
//        else if (age >= 13 && age <= 19)
//        {
//            Console.WriteLine("Teenager");
//        }
//        else
//        {
//            Console.WriteLine("Adult");
//        }
//    }
//}


//using System;

//class Program
//{
//    static void Main()
//    {
//        // Ask user to input a number
//        Console.Write("Enter a number (1–7): ");
//        int dayNumber = Convert.ToInt32(Console.ReadLine());

//        // Use switch to determine the day of the week
//        switch (dayNumber)
//        {
//            case 1:
//                Console.WriteLine("Sunday");
//                break;
//            case 2:
//                Console.WriteLine("Monday");
//                break;
//            case 3:
//                Console.WriteLine("Tuesday");
//                break;
//            case 4:
//                Console.WriteLine("Wednesday");
//                break;
//            case 5:
//                Console.WriteLine("Thursday");
//                break;
//            case 6:
//                Console.WriteLine("Friday");
//                break;
//            case 7:
//                Console.WriteLine("Saturday");
//                break;
//            default:
//                Console.WriteLine("Invalid day number");
//                break;
//        }
//    }
//}


//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter a number (N): ");
//        int N = Convert.ToInt32(Console.ReadLine());

//        int sum = 0;

//        for (int i = 1; i <= N; i++)
//        {
//            sum += i; // Add each number to sum
//        }

//        Console.WriteLine("Sum from 1 to " + N + " = " + sum);
//    }
//}

//using System;

//class Program
//{
//    static void Main()
//    {
//        int i = 1;

//        while (i <= 20)
//        {
//            if (i % 4 == 0)
//            {
//                i++;
//                continue; // Skip multiples of 4
//            }

//            if (i == 15)
//                break; // Stop when number is 15

//            Console.WriteLine(i);
//            i++;
//        }
//    }
//}


//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] numbers = { 5, 10, 15, 20, 25 };
//        int sum = 0;

//        foreach (int num in numbers)
//        {
//            sum += num;
//        }

//        Console.WriteLine("Sum of all elements in the array = " + sum);
//    }
//}

//using System;

//class Program
//{
//    static void Main()
//    {
//        bool isValid = true;

//        try
//        {
//            Console.Write("Enter a number: ");
//            string input = Console.ReadLine();
//            int number = Convert.ToInt32(input);
//            Console.WriteLine("You entered: " + number);
//        }
//        catch (FormatException)
//        {
//            Console.WriteLine("Invalid number format");
//            isValid = false;
//        }
//        finally
//        {
//            if (isValid)
//            {
//                Console.WriteLine("Program Executed");
//            }
//        }
//    }
//}

//using System;

//class Program
//{
//    static void Main()
//    {
//        try
//        {
//            Console.Write("Enter your password: ");
//            string password = Console.ReadLine();

//            if (password.Length < 6)
//            {
//                // Throw exception if password too short
//                throw new Exception("Password must be at least 6 characters.");
//            }

//            Console.WriteLine("Password satisfied the requirement");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine(ex.Message);
//        }
//    }
//}
