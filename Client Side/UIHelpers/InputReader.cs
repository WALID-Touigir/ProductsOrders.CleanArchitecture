using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientSideManagment.UIHelpers
{
    public static class InputReader
    {
        public static int ReadInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Invalid number, try again.");
            }
        }


        public static double ReadDouble(string message)
        {
            double value;
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Invalid number, try again.");
            }
        }

        public static string ReadString(string message)
        {
            string txt;
            while(true)
            {
                Console.Write(message);
                txt = Console.ReadLine();

                if (!string.IsNullOrEmpty(txt))
                    break;
            }

            return txt;
        }

        public static bool Confirm(string message)
        {
            Console.Write($"{message} (y/n): ");
            var key = Console.ReadKey().KeyChar;
            Console.WriteLine();
            return key == 'y' || key == 'Y';
        }
    }



}


















    

