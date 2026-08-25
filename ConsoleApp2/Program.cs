using System;
using System.Linq;

public class Program
{
    public static void Main()
    {
     
        double[] numbers = new double[3];

     
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Enter number {i + 1}: ");

      
            numbers[i] = Convert.ToDouble(Console.ReadLine());

             )
        }

  
        Console.WriteLine($"The average is: {numbers.Average()}");
    }
}