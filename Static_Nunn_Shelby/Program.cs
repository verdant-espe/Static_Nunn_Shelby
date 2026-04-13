namespace Static_Nunn_Shelby
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Calls and executes integer arguments

            // Prints out title for integer arguments
            Console.WriteLine("Integer Operations");

            // Prints out addition result
            Console.WriteLine(Calculate.Add(24, 64));

            // Prints out subtraction result
            Console.WriteLine(Calculate.Sub(57, 14));

            // Prints out multiplication result
            Console.WriteLine(Calculate.Sub(12, 8));

            // Prints out division result
            Console.WriteLine(Calculate.Sub(46, 4));



            // Calls and executes float arguments

            // Prints out title for float arguments
            Console.WriteLine("Float Operations");

            // Prints out addition result
            Console.WriteLine(Calculate.Add(5.5f, 4.2f));

            // Prints out subtraction result
            Console.WriteLine(Calculate.Sub(8.9f, 7.6f));

            // Prints out multiplication result
            Console.WriteLine(Calculate.Sub(9.3f, 1.5f));

            // Prints out division result
            Console.WriteLine(Calculate.Sub(8.1f, 5.5f));
        }
    }
}
