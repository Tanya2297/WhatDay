using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatDay2
{
    internal enum MonthName
    {
        January, February, March, April, May, June,
        July, August, September, October, November, December
    }

    internal class Program
    {
        // Массив с количеством дней в месяцах(для невисокосного года)
        static int[] DaysInMonths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        static void Main(string[] args)
        {
            {
                // Запрашиваем день года
                Console.Write("Please enter a day number between 1 and 365: ");
                string line = Console.ReadLine();
                int dayNum = int.Parse(line);

                int monthNum = 0; // 0 соответствует январю

                // Проходим по месяцам, пока не найдём тот, в который попадает день
                foreach (int daysInMonth in DaysInMonths)
                {
                    if (dayNum <= daysInMonth)
                    {
                        break; // день найден, выходим из цикла
                    }
                    else
                    {
                        dayNum -= daysInMonth; // вычитаем дни полного месяца
                        monthNum++;            // переходим к следующему месяцу
                    }
                }

                // Преобразуем номер месяца в название (используя перечисление)
                MonthName temp = (MonthName)monthNum;
                string monthName = temp.ToString();

                // Выводим результат
                Console.WriteLine("{0} {1}", dayNum, monthName);


            }
        }
    }
}
