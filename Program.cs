using System;

class Program
{
    static void Main()
    {
        // q1
        /*
        Console.Write("Enter dividend: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Enter divisor: ");
        int b = int.Parse(Console.ReadLine());
        try
        {
            int result = a / b;
            Console.WriteLine("Result: " + result);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: Cannot divide by zero.");
        }
        finally
        {
            Console.WriteLine("Operation complete");
        }
        //////////////////////////////////////////////////////////////
        // finally block always runs whether an exception occurred or not
        // used for cleanup like closing files or releasing resources
        ///////////////////////////////////////////////////////////////////
        */




        // q2
        /*
        int x, y;
        Console.Write("Enter X (positive): ");
        while (!int.TryParse(Console.ReadLine(), out x) || x <= 0)
            Console.Write("Invalid. Enter positive X: ");

        Console.Write("Enter Y (greater than 1): ");
        while (!int.TryParse(Console.ReadLine(), out y) || y <= 1)
            Console.Write("Invalid. Enter Y greater than 1: ");

        Console.WriteLine($"X = {x}, Y = {y}");
        /////////////////////////////////////////////////////////////////////////
        // int.TryParse returns false instead of throwing exception on invalid input
        // safer and avoids FormatException crashes
        //////////////////////////////////////////////////////////////////////////
        */
          


        // q3
        /*
        int? nullableInt = null;
        int value = nullableInt ?? 42;
        Console.WriteLine("Value with ??: " + value);

        nullableInt = 10;
        Console.WriteLine("HasValue: " + nullableInt.HasValue);
        Console.WriteLine("Value: " + nullableInt.Value);

        int? empty = null;
        Console.WriteLine("HasValue: " + empty.HasValue);
        ///////////////////////////////////////////////////////
        // empty.Value would throw InvalidOperationException
        // always check HasValue before accessing Value
        ///////////////////////////////////////////////////////
        */




        // q4
        /*
        int[] arr = new int[5] { 10, 20, 30, 40, 50 };
        try
        {
            Console.WriteLine(arr[10]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Error: Index out of bounds!");
        }
        /////////////////////////////////////////////////////////////
        // Checking bounds prevents crashes and undefined behavior
        // Always ensure index >= 0 && index < array.Length
        ////////////////////////////////////////////////////////////
        */



        // q5
        /*
        int[,] grid = new int[3, 3];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"Enter grid[{i},{j}]: ");
                grid[i, j] = int.Parse(Console.ReadLine());
            }

        for (int i = 0; i < grid.GetLength(0); i++)
        {
            int rowSum = 0;
            for (int j = 0; j < grid.GetLength(1); j++) rowSum += grid[i, j];
            Console.WriteLine($"Row {i} sum: {rowSum}");
        }

        for (int j = 0; j < grid.GetLength(1); j++)
        {
            int colSum = 0;
            for (int i = 0; i < grid.GetLength(0); i++) colSum += grid[i, j];
            Console.WriteLine($"Col {j} sum: {colSum}");
        }
        ///////////////////////////////////////////////////////////////////
        // GetLength(0) = number of rows, GetLength(1) = number of columns
        ///////////////////////////////////////////////////////////////////
        */




        // q6
        /*
        int[][] jagged = new int[3][];
        jagged[0] = new int[2];
        jagged[1] = new int[4];
        jagged[2] = new int[3];

        for (int i = 0; i < jagged.Length; i++)
            for (int j = 0; j < jagged[i].Length; j++)
            {
                Console.Write($"jagged[{i}][{j}]: ");
                jagged[i][j] = int.Parse(Console.ReadLine());
            }

        for (int i = 0; i < jagged.Length; i++)
        {
            foreach (var val in jagged[i]) Console.Write(val + " ");
            Console.WriteLine();
        }
        /////////////////////////////////////////////////////////////////////////
        // Jagged: each row is a separate array object on heap (flexible sizes)
        // Rectangular: one contiguous block of memory (fixed sizes
        /////////////////////////////////////////////////////////////////////////
        */



        // q7
        /*
        string? input = null;
        Console.Write("Enter a value (or press Enter to skip): ");
        string userInput = Console.ReadLine();
        if (userInput != "") input = userInput;

        Console.WriteLine("Value: " + (input ?? "null"));
        string forced = input!; // null-forgiveness operator suppresses warning
        /////////////////////////////////////////////////////////////////////////
        // Nullable reference types prevent NullReferenceException at compile time
        // by warning when you might dereference a null value
        ////////////////////////////////////////////////////////////////////////////
        */



        // q8
        /*
        int num = 42;
        object boxed = num; // boxing
        Console.WriteLine("Boxed: " + boxed);

        try
        {
            int unboxed = (int)boxed; // unboxing
            Console.WriteLine("Unboxed: " + unboxed);

            double wrong = (double)boxed; // invalid cast
        }
        catch (InvalidCastException)
        {
            Console.WriteLine("Error: Invalid cast during unboxing!");
        }
        ///////////////////////////////////////////////////////////////
        // Boxing/unboxing causes heap allocation and GC pressure
        // Avoid in performance-critical loops
        /////////////////////////////////////////////////////////////////
        */



        // q9
        /*
        SumAndMultiply(4, 5, out int sum, out int product);
        Console.WriteLine("Sum: " + sum);
        Console.WriteLine("Product: " + product);
        ///////////////////////////////////////////////////////////////////
        // out parameters must be assigned inside the method before use
        // because caller doesn't need to initialize them first
        /////////////////////////////////////////////////////////////////
        */



        // q10
        /*
        PrintString("Hello");
        PrintString("Hi", 3);
        PrintString(times: 2, text: "Hey"); // named parameters
        /////////////////////////////////////////////////////////////////////////////////////////
        // Optional parameters must be at end so compiler can match positional args correctly
        /////////////////////////////////////////////////////////////////////////////////////////
        */


        // q11
        /*
        int[]? nullableArr = null;
        Console.WriteLine("Length: " + nullableArr?.Length);
        nullableArr = new int[] { 1, 2, 3 };
        Console.WriteLine("Length: " + nullableArr?.Length);
        /////////////////////////////////////////////////////////////////////////////////////
        // ?. returns null instead of throwing NullReferenceException when object is null
        //////////////////////////////////////////////////////////////////////////////////
        */




        // q12
        /*
        Console.Write("Enter day name: ");
        string day = Console.ReadLine();
        int dayNum = day.ToLower() switch
        {
            "monday"    => 1,
            "tuesday"   => 2,
            "wednesday" => 3,
            "thursday"  => 4,
            "friday"    => 5,
            "saturday"  => 6,
            "sunday"    => 7,
            _           => -1
        };
        Console.WriteLine(dayNum == -1 ? "Invalid day" : "Day number: " + dayNum);
        //////////////////////////////////////////////////////////////////////////////////
        // switch expression preferred when mapping one value to another cleanly
        // more concise and readable than if-else chains
        ////////////////////////////////////////////////////////////////////////////////
        */


        // q13
        /*
        Console.WriteLine("Sum of 1,2,3: " + SumArray(1, 2, 3));
        int[] arr = { 4, 5, 6 };
        Console.WriteLine("Sum of array: " + SumArray(arr));
        ////////////////////////////////////////////////////////////////////////////////////
        // params must be last parameter, only one params per method, always an array type
        //////////////////////////////////////////////////////////////////////////////////////
        */

        // q14
        Console.Write("Enter a positive integer: ");
        int n = int.Parse(Console.ReadLine());
        for (int i = 1; i <= n; i++)
            Console.Write(i + (i < n ? ", " : "\n"));

        // q15
        Console.Write("Enter a number for multiplication table: ");
        int m = int.Parse(Console.ReadLine());
        for (int i = 1; i <= 12; i++)
            Console.Write(m * i + (i < 12 ? ", " : "\n"));

        // q16
        Console.Write("Enter a number to list even numbers: ");
        int limit = int.Parse(Console.ReadLine());
        bool first = true;
        for (int i = 2; i <= limit; i += 2)
        {
            if (!first) Console.Write(", ");
            Console.Write(i);
            first = false;
        }
        Console.WriteLine();

        // q17
        Console.Write("Enter base: ");
        int baseNum = int.Parse(Console.ReadLine());
        Console.Write("Enter exponent: ");
        int exp = int.Parse(Console.ReadLine());
        int power = 1;
        for (int i = 0; i < exp; i++) power *= baseNum;
        Console.WriteLine(baseNum + "^" + exp + " = " + power);

        // q18
        Console.Write("Enter a string to reverse: ");
        string str = Console.ReadLine();
        char[] chars = str.ToCharArray();
        Array.Reverse(chars);
        Console.WriteLine("Reversed: " + new string(chars));

        // q19
        Console.Write("Enter an integer to reverse: ");
        string numStr = Console.ReadLine();
        char[] digits = numStr.ToCharArray();
        Array.Reverse(digits);
        Console.WriteLine("Reversed: " + new string(digits));

        // q20
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine());
        int[] numbers = new int[size];
        for (int i = 0; i < size; i++)
        {
            Console.Write($"Enter element {i}: ");
            numbers[i] = int.Parse(Console.ReadLine());
        }
        int maxDist = 0;
        for (int i = 0; i < size; i++)
            for (int j = i + 1; j < size; j++)
                if (numbers[i] == numbers[j])
                    maxDist = Math.Max(maxDist, j - i - 1);
        Console.WriteLine("Longest distance: " + maxDist);

        // q21
        Console.Write("Enter a sentence: ");
        string sentence = Console.ReadLine();
        string[] words = sentence.Split(' ');
        Array.Reverse(words);
        Console.WriteLine(string.Join(" ", words));
    }

    static void SumAndMultiply(int a, int b, out int sum, out int product)
    {
        sum = a + b;
        product = a * b;
    }

    static void PrintString(string text, int times = 5)
    {
        for (int i = 0; i < times; i++) Console.WriteLine(text);
    }

    static int SumArray(params int[] numbers)
    {
        int total = 0;
        foreach (var n in numbers) total += n;
        return total;
    }
}