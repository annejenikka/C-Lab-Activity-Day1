namespace Day1_Activity_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Temperature:");
            double Celsius = double.Parse(Console.ReadLine());
            double Fahrenheight = (Celsius * 9 / 5) + 32 ;
            Console.WriteLine(Celsius + "is equal to" + Fahrenheight);

        }
    }
}
