using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DebugDemo
{
    internal class Program
    {
        //Debugging Demo Application
        //Press F10 to step over
        static void Main(string[] args)
        {
            // Checking a Number is Palindrome or not

            int num;
            Console.WriteLine( "enter a number :");
            num = Convert.ToInt32(Console.ReadLine());
            if(IsPalindrome(num))  // (F9) create breakpoint here
            {
                Console.WriteLine("{0} is a Palindrome number", num);
            }
            else
            {
                Console.WriteLine("{0} is not a Palindrome number", num);
            }
            Console.ReadLine(); //(F9)  create breakpoint here to check the output

        }

        private static bool IsPalindrome(int num)
        {
              int rev=0, rem;
          //  int temp= num;   //Correct code
            while (num>0) // (F9) create breakpoint here to check the value of num, rev, rem
            {
                rem = num % 10;
                rev = rev * 10 + rem;
                num = num / 10;
                }
            //  if(temp==rev)  // Correct code
            if (num==rev)
              {
                    return true;
                }
                else
                {
                    return false;
                }
        }
    }
}
