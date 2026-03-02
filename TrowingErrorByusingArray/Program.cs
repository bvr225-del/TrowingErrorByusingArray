using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThrowingErrorByusingArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declare an array of max index 4
            int[] arr = { 1, 2, 3, 4, 5 };
            Console.WriteLine("************Displaying Array Starts here***************");
            // Display values of array elements
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
            Console.WriteLine("************Displaying Array Ends here***************");
            try
            {
                // Try to access invalid index of array
                Console.WriteLine(arr[7]);
                // An exception is thrown upon executing
                // the above line
            }
            catch (IndexOutOfRangeException e)//catch block witll catch the errors and we can print or log some where.
            {
                // is used to display the type of exception
                // that has occurred to the user.
                Console.WriteLine("An Exception has occurred: " + e.Message);
                Console.WriteLine("An Exception has occurred: " + e.StackTrace);
                Console.WriteLine("An Exception has occurred: " + e.InnerException);
                Console.ReadLine();
            }
            //Finally block is optional block.if you are not write here.it will not throw any error.it is not a mandatory
            //finally
            //{

            //}
        }
    }
}
/* output
 * ************Displaying Array Starts here***************
1
2
3
4
5
************Displaying Array Ends here***************
An Exception has occurred: Index was outside the bounds of the array.
An Exception has occurred: at ThrowingErrorByusingArray.Program.Main(String[] args) in D:\My Examples Practise\C#\TrowingErrorByusingArray\TrowingErrorByusingArray\Program.cs:line 25
An Exception has occurred:

*/