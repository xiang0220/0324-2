namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyPoint pt = new MyPoint(X = 10), Y = 10 );

            Console.WriteLine(pt.X.ToString());
            Console.WriteLine(pt.Y.ToString());
        }
    }
}