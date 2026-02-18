using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatDay3
{
    internal class Program
    {
        static int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        static void Main(string[] args)
        {
            Console.Write("WhatDay3 \n");

            try
            {
                Console.Write("Please enter a day number between 1 and 365: ");
                string line = Console.ReadLine();
                int dayNum = int.Parse(line);

                if (dayNum < 1 || dayNum > 365)
                {
                    throw new ArgumentOutOfRangeException("Day out of range");
                }

                int monthNum = 1;

                foreach (int daysInCurrentMonth in daysInMonth)
                {
                    if (dayNum <= daysInCurrentMonth)
                    {
                        break;
                    }
                    else
                    {
                        dayNum -= daysInCurrentMonth;
                        monthNum++;
                    }
                }

                MonthName temp = (MonthName)monthNum;
                string monthName = temp.ToString();

                Console.WriteLine("{0} {1}", monthName, dayNum);
            }
            catch (Exception caught)
            {
                Console.WriteLine(caught);
            }

        }
    }
}
