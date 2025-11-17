using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9052_questions
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //for each question:
            //1. follow (draw) based on the input from Main
            //2. change array in one place to reverse output of first function
            //3. in one simple line - what do each of both functions do?
            //4. what is the complexity?


            //Q1
            int[] a = { 5, 7, 9, 15, 18 };
            Console.WriteLine(Sud1(a, 4, a.Length - 1)); 

            //Q2
            int[] b = { 3, 7, 2, 9, 1, 12 };
            Console.WriteLine(What1(b, 3));              
            Console.WriteLine(What2(b, b.Length - 1));   

            //Q3
            int[] c = { 1, -2, 4, -5, -6 };
            Console.WriteLine(Sod1(c, c.Length - 1)); 
            Console.WriteLine(Sod2(c, c.Length - 1)); 
        }



        static bool Sud1(int[] arr, int k, int i)
        {
            if (i == 0) return true;
            if (Math.Abs(arr[i] - arr[i - 1]) > k) return false;
            return Sud1(arr, k, i - 1);
        }

        //Q2

        public static bool What1(int[] arr, int i)
        {
            if (i == 0) return true;

            if (arr[i] <= arr[i - 1])
                return false;

            return What1(arr, i - 1);
        }

        public static int What2(int[] arr, int i)
        {
            if (i < 0) return 0;

            int count = What2(arr, i - 1);

            if (What1(arr, i))
                count++;

            return count;
        }

        //Q3

        static bool Sod1(int[] arr, int i)
        {
            if (i == 0) return true;
            if (arr[i] * arr[i - 1] >= 0)
                return false;
            return Sod1(arr, i - 1);
        }

        public static int Sod2(int[] arr, int i)
        {
            if (i == 0) return 1;

            if (Sod1(arr, i))
                return i + 1;

            return Sod2(arr, i - 1);
        }




    }
}
