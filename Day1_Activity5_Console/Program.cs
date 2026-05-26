namespace Day1_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("insert the rectangle width?");
            double width = double.Parse(Console.ReadLine());
            Console.WriteLine("insert the rectangle height?");
            double height = double.Parse(Console.ReadLine());
            double RectangleArea = (width * height);
            Console.WriteLine($"RectangleArea:{RectangleArea}");
            Console.WriteLine("insert the radius of a circle?");
            double radius = double.Parse(Console.ReadLine());
            double CircleArea = Math.PI * radius * radius;
            Console.WriteLine($"CircleArea:{CircleArea}");
            Console.ReadKey();


        }
    }
}
