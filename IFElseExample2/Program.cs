using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFElseExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Note: - If condition is true it executes the If block. Otherwise it goes to else block.          
            Console.WriteLine("enter Day Temparature number");
            int temperature = int.Parse(Console.ReadLine());
            if (temperature > 30)//If condition is true it executes the If block
            {
                Console.WriteLine("It's hot outside");
            }
            else   //If condition not satisfies it will go to else block.
            {
                Console.WriteLine("It's not too hot");
            }
            Console.ReadLine();
        }
    }
}
