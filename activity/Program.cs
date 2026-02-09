using System;

namespace MathApp
{
    class MathProgram
    {

        static void Main(string[] args)
        {
            double length = -12.5;
            double width = 8.3;
            double radius = 4.0;

            
            double absoluteLength = Math.Abs(length);

            double areaofSquare = Math.Pow(width, 2);

            double squareRootOfArea = Math.Sqrt(areaofSquare);

            double roundedWidth = Math.Round(width, 1);

            double largerValue = Math.Max(absoluteLength, roundedWidth);

            Console.WriteLine("Absolute Length: " + absoluteLength); 
            Console.WriteLine("Area of Square:" + areaofSquare);
            Console.WriteLine("Square Root of Area: " + squareRootOfArea);
            Console.WriteLine("Rounded Width: " + roundedWidth);
            Console.WriteLine("Larger Value:" + largerValue);

            Console.ReadLine();
        }
    }
}