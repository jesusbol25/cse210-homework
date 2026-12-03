using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();

        Square S1 = new Square("Red", 3);
        shapes.Add(S1);

        Circle S2 = new Circle("Blue", 6);
        shapes.Add(S2);

        Rectangle S3 = new Rectangle("Green", 4, 5);
        shapes.Add(S3);

        foreach (Shape s in shapes)
        {
            string color = s.GetColor();
            double area = s.GetArea(); 
            Console.WriteLine($"The {color} Shape has an area of {area:F2}");
        }

    }
    

}