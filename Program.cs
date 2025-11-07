using System;

namespace ConsoleApp1
{
    class Program
    {

        //Task - 1
        //        static void Main(string[] args)
        //    {

        //    string userName = "Samana";
        //    int luckyNumber = 11;

        //    Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");
        //    }
        //      }
        //}

        //Task - 2
        //        static void Main(string[] args)
        //{

        //    //Circle.PI = 3.1469;
        //    double radius = 6;

        //    double area = Circle.CalculateArea(radius);
        //    double perimeter = Circle.CalculatePerimeter(radius);

        //    Console.WriteLine($"For a circle with radius {radius}:");
        //    Console.WriteLine($"Area = {area}");
        //    Console.WriteLine($"Perimeter = {perimeter}");
        //}
        //    }
        //}

        //class Circle
        //{

        //    public const double PI = 3.14;

        //    public static double CalculateArea(double radius)
        //    {
        //        return PI * radius * radius;
        //    }

        //    public static double CalculatePerimeter(double radius)
        //    {
        //        return 2 * PI * radius;
        //    }
        //}

        //        //TASK - 3

        //        static void Main(string[] args)
        //        {

        //            byte byteVar = 355;
        //            short shortVar = 42000;
        //            int intVar = 200000;
        //            long longVar = 10000000000L;
        //            float floatVar = 3.14F;
        //            double doubleVar = 9.81;
        //            decimal decimalVar = 123.4567M;
        //            char charVar = 'S';
        //            bool boolVar = true;


        //            int number = 42;
        //            string numberAsString = number.ToString();

        //            string stringValue = "3.14";
        //            double stringToDouble = Convert.ToDouble(stringValue);


        //            Console.WriteLine("=== Data Types and Type Conversion ===");
        //            Console.WriteLine($"byteVar (byte): {byteVar}");
        //            Console.WriteLine($"shortVar (short): {shortVar}");
        //            Console.WriteLine($"intVar (int): {intVar}");
        //            Console.WriteLine($"longVar (long): {longVar}");
        //            Console.WriteLine($"floatVar (float): {floatVar}");
        //            Console.WriteLine($"doubleVar (double): {doubleVar}");
        //            Console.WriteLine($"decimalVar (decimal): {decimalVar}");
        //            Console.WriteLine($"charVar (char): {charVar}");
        //            Console.WriteLine($"boolVar (bool): {boolVar}");

        //            Console.WriteLine("\n=== Type Conversions ===");
        //            Console.WriteLine($"Integer 42 converted to string: \"{numberAsString}\"");
        //            Console.WriteLine($"String \"3.14\" converted to double: {stringToDouble}");
        //            //       }
        //        }
        //    }
        //}

        // Task - 4

        //        static void Main(string[] args)
        //        {

        //            int[] favoriteNumbers = { 6, 9, 3, 7, 1 };

        //            Console.WriteLine("=== Original Array ===");
        //            foreach (int num in favoriteNumbers)
        //            {
        //                Console.Write(num + " ");
        //            }

        //            Array.Sort(favoriteNumbers);
        //            Console.WriteLine("\n\n=== Sorted Array (Ascending) ===");
        //            foreach (int num in favoriteNumbers)
        //            {
        //                Console.Write(num + " ");
        //            }

        //            Array.Reverse(favoriteNumbers);
        //            Console.WriteLine("\n\n=== Reversed Array (Descending) ===");
        //            foreach (int num in favoriteNumbers)
        //            {
        //                Console.Write(num + " ");
        //            }

        //            int searchNumber = 7;
        //            int position = Array.IndexOf(favoriteNumbers, searchNumber);

        //            Console.WriteLine($"\n\nThe number {searchNumber} is at index position: {position}");
        //        }
        //    }
        //}

        // TASK - 5

        //    static void Main(string[] args)
        //    {
        //        DateTime birthDate = new DateTime(2005, 12, 14);

        //        DateTime currentDate = DateTime.Now;

        //        TimeSpan ageSpan = currentDate - birthDate;

        //        double ageInYears = ageSpan.TotalDays / 365.25;

        //        Console.WriteLine("=== DateTime and TimeSpan Example ===");
        //        Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
        //        Console.WriteLine($"Current Date: {currentDate}");
        //        Console.WriteLine($"Age (in years): {Math.Floor(ageInYears)}");

        //        DateTime newDate = birthDate.AddDays(10);
        //        Console.WriteLine($"\nBirthdate + 10 days = {newDate.ToShortDateString()}");
        //    }
        //}
        //}

        // TASK - 6

        //        static void Main(string[] args)
        //        {

        //            List<string> fruits = new List<string> { "Kiwi", "Mango", "Apple" };


        //            fruits.Add("Orange");


        //            fruits.Remove("Apple");


        //            Console.WriteLine("=== List of Fruits ===");
        //            foreach (string fruit in fruits)
        //            {
        //                Console.WriteLine(fruit);
        //            }


        //            Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
        //        {
        //              { 1, "Kiwi" },
        //              { 2, "Mango" },
        //              { 3, "Orrange" }
        //         };


        //            fruitDictionary.Add(4, "Avocado");


        //            Console.WriteLine("\n=== Fruit Dictionary ===");
        //            foreach (KeyValuePair<int, string> entry in fruitDictionary)
        //            {
        //                Console.WriteLine($"ID: {entry.Key}, Fruit: {entry.Value}");
        //            }
        //        }
        //    }
        //}
    }
}