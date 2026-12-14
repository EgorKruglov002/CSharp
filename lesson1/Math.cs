using System;
using System.Collections.Generic;
using System.Text;

namespace lesson1
{
    public class Math
    {
        public double Sum(int[] numbers) // заменили internal protected на public
        {
            var result = 0;
            foreach (var elm in numbers)
                result += elm;
            return result;
        }

        public double Max(int[] numbers)
        {
            var result = numbers[0];
            foreach (var elm in numbers)
                if (elm > result)
                    result = elm;
            return result;
        }

        public double Min(int[] numbers) // заменили protected на public
        {
            var result = numbers[0];
            foreach (var elm in numbers)
                if (elm < result)
                    result = elm;
            return result;
        }

        public double factorial(int number)
        {
            var result = 1;
            for (int i = number; i > 1; i--)
                result *= i;
            return result;
        }
    }
}
