using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_Nunn_Shelby
{
    internal class Calculate
    {
        // Creates a public static float named result
        public static float result = 0.0f;

        // Creates a static constructor for Calculate
        static Calculate()
        {
            // Initializes the value of result to 0.0f
            result = 0.0f;
        }


        // INTEGER OPERATIONS

        // Creates a method that adds two int numbers together
        public static int Add(int x, int y)
        {
            // Returns the result
            return x + y;
        }

        // Creates a method that subtracts two int numbers together
        public static int Sub(int x, int y)
        {
            // Returns the result
            return x - y;
        }

        // Creates a method that multiplies two int numbers together
        public static int Mult(int x, int y)
        {
            // Returns the result
            return x * y;
        }

        // Creates a method that divides two int numbers together
        public static int Div(int x, int y)
        {
            // Returns the result
            return x / y;
        }


        // FLOAT OPERATORS

        // Creates a method that adds two float numbers together
        public static float Add(float x, float y)
        {
            // Returns the result
            return x + y;
        }

        // Creates a method that subtracts two float numbers together
        public static float Sub(float x, float y)
        {
            // Returns the result
            return x - y;
        }

        // Creates a method that multiplies two float numbers together
        public static float Mult(float x, float y)
        {
            // Returns the result
            return x * y;
        }

        // Creates a method that divides two float numbers together
        public static float Div(float x, float y)
        {
            // Returns the result
            return x / y;
        }

    }
}
