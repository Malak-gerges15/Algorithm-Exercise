using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace linear_search_implemantation
{
    public class Program
    {
        static public int linearSearching<T>(T[]arr,T x)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].Equals(x)) //Equal With Genaric
                    return i;

            }
            return -1;

        }
        static void Main(string[] args)
        {
            int[] numbers1 = { 7, 15, 22, 9, 31, 18, 25 };
            int x1 = 31;
            Console.WriteLine("Result 1: " + linearSearching(numbers1, x1));

           
            string[] names = { "Malak", "Bassem", "Sara", "Mariam", "Jack" };
            string x2 = "Mariam";
            Console.WriteLine("Result 2: " + linearSearching(names, x2));

            
            int[] numbers2 = { 100, 200, 300, 400, 500 };
            int x3 = 250;
            Console.WriteLine("Result 3: " + linearSearching(numbers2, x3));


            Console.ReadKey();
            
                
            
        }
    }
}
