using System;
using System.Collections.Generic;
using System.Text;

namespace Class207
{
    public class Math
    {
        internal double sum(double num1, double num2)
        {
            return num1 + num2;
        }
        internal double minus(double num1, double num2)
        {
            return num1 - num2;
        }
        internal double multiplication(double num1, double num2)
        {
            return num1 * num2;
        }
        internal double del(double num1, double num2)
        {
            if (num1 == num2)
            {
                Console.WriteLine("Ошибка");
                return 0;
            }
            else
            {
                return num1 / num2;
            }
        }
        internal double persent(double num1, double num2)
        {
            return num1 * num2 / 100;
        }
        internal double fact(double num1)
        {
            long fact = 1;
            for (int i = 1; i <= num1; i++)
            {
                fact *= i;
            }
            double result = fact;
            return result;
        }
        internal double ArraySum (double [] numbers)
        {
            if (numbers == null || numbers.Length == 0)
            {
                return 0;
            }

            var total = 0.0;
            foreach (var i in numbers)
            {
                total += 1;
            }
            return total;
                
        }
        internal double ArrayMax(double[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
            {
                return 0;
            }

            double max = numbers[0];
            for (int i = 0;  i < numbers.Length; i++)
            {
                if (max < numbers[i])
                max = numbers[i];
            }
            return max;

        }
        internal double ArrayMin(double[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
            {
                return 0;
            }

            double min = numbers[0];
            for (int i = 0; i < numbers.Length; i++)
            {
                if (min > numbers[i])
                    min = numbers[i];
            }
            return min;

        }

    }
}
