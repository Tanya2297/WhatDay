using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatDay3;   // для использования перечисления MonthName

namespace WhatDay4
{
    internal class Program
    {
        // Количество дней в месяцах обычного года
        static int[] DaysInMonths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        // Количество дней в месяцах високосного года
        static int[] DaysInLeapMonths = { 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        static void Main(string[] args)
        {
            Console.Write("WhatDay4 \n");

            // Запрашиваем год
            Console.Write("Please enter the year: ");
            string line = Console.ReadLine();
            int yearNum = int.Parse(line);

            // Определяем, является ли год високосным
            bool isLeapYear = (yearNum % 4 == 0) && (yearNum % 100 != 0 || yearNum % 400 == 0);
            if (isLeapYear)
            {
                Console.WriteLine(" IS a leap year");
            }
            else
            {
                Console.WriteLine(" is NOT a leap year");
            }

            // Максимальный номер дня в зависимости от високосности
            int maxDayNum = isLeapYear ? 366 : 365;

            // Запрашиваем день года
            Console.Write("Please enter a day number between 1 and {0}: ", maxDayNum);
            line = Console.ReadLine();
            int dayNum = int.Parse(line);

            // Проверяем, что день попадает в допустимый диапазон
            if (dayNum < 1 || dayNum > maxDayNum)
            {
                throw new ArgumentOutOfRangeException("Day out of range");
            }

            // Определяем месяц и день
            int monthNum = 0; // 0 – январь, 1 – февраль и т.д.

            if (isLeapYear)
            {
                foreach (int daysInMonth in DaysInLeapMonths)
                {
                    if (dayNum <= daysInMonth)
                        break;
                    dayNum -= daysInMonth;
                    monthNum++;
                }
            }
            else
            {
                foreach (int daysInMonth in DaysInMonths)
                {
                    if (dayNum <= daysInMonth)
                        break;
                    dayNum -= daysInMonth;
                    monthNum++;
                }
            }

            // Преобразуем номер месяца в название (перечисление из проекта WhatDay3)
            MonthName month = (MonthName)monthNum;
            Console.WriteLine("Month: {0}, day: {1}", month, dayNum);

        }
    }
}
