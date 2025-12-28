using System;
using System.Drawing;

namespace WH07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle c = new Circle(5);
            c.circleInfo();

            Rectangle r = new Rectangle(4, 6);
            r.rectangleInfo();

            Cylinder cy = new Cylinder(5, 10);
            cy.cylinderInfo();
        }

        class Circle
        {
            private double radius;
            private double Radius;

            public double Redius
            {
                get
                {
                    return radius;
                }
                set
                {
                    radius = value;
                }
            }

            public Circle(double radius)
            {
                Radius = radius;
            }

            public double Area()
            {
                return Math.PI * Radius * Radius;
            }

            public void circleInfo()
            {
                Console.WriteLine("Circle");
                Console.WriteLine($"Radius = {Radius}");
                Console.WriteLine($"Area   = {Area():F2}");
                Console.WriteLine();
            }
        }

        class Rectangle
        {
            private double Width;
            private double Height;

            public double width
            {
                get { return width; }
                set { width = value; }
            }

            public double height
            {
                get { return height; }
                set { height = value; }
            }

            public Rectangle(double width, double height)
            {
                Width = width;
                Height = height;
            }

            public double Area()
            {
                return Width * Height;
            }

            public void rectangleInfo()
            {
                Console.WriteLine("Rectangle");
                Console.WriteLine($"Width  = {Width}");
                Console.WriteLine($"Height = {Height}");
                Console.WriteLine($"Area   = {Area():F2}");
                Console.WriteLine();
            }
        }

        class Cylinder
        {
            private double radius;
            private double length;

            public double Radius
            {
                get { return radius; }
                set { radius = value; }
            }

            public double Length
            {
                get { return length; }
                set { length = value; }
            }

            public Cylinder(double radius, double length)
            {
                Radius = radius;
                Length = length;
            }

            public double Area()
            {
                return 2 * Math.PI * Radius * Radius +
                       2 * Math.PI * Radius * Length;
            }

            public double Volume()
            {
                return Math.PI * Radius * Radius * Length;
            }

            public void cylinderInfo()
            {
                Console.WriteLine("Cylinder");
                Console.WriteLine($"Radius = {Radius}");
                Console.WriteLine($"Length = {Length}");
                Console.WriteLine($"Area   = {Area():F2}");
                Console.WriteLine($"Volume = {Volume():F2}");
                Console.WriteLine();
            }
        }
    }
}
