using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace WhatDayDateTimeFormatting
{
    // Перечисление для выбора действия после выполнения или ошибки
    enum MenuChoice
    {
        Continue,
        Exit
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("WhatDayDateTimeFormatting (using DateTime)\n");

            MenuChoice choice = MenuChoice.Continue;

            while (choice == MenuChoice.Continue)
            {
                try
                {
                    // Ввод года
                    Console.Write("Please enter the year: ");
                    int yearNum = int.Parse(Console.ReadLine());

                    // Определение високосности
                    bool isLeapYear = DateTime.IsLeapYear(yearNum);
                    int maxDayNum = isLeapYear ? 366 : 365;

                    Console.WriteLine($"Year {yearNum} {(isLeapYear ? "IS" : "is NOT")} a leap year");

                    // Ввод дня года
                    Console.Write($"Please enter a day number between 1 and {maxDayNum}: ");
                    int dayNum = int.Parse(Console.ReadLine());

                    if (dayNum < 1 || dayNum > maxDayNum)
                    {
                        throw new ArgumentOutOfRangeException(nameof(dayNum), "Day out of range");
                    }

                    // Создание даты из дня года
                    DateTime date = new DateTime(yearNum, 1, 1).AddDays(dayNum - 1);

                    // получениt локализованной информации (например, номер недели)
                    CultureInfo currentCulture = CultureInfo.CurrentCulture;

                    // Вывод результата в разных форматах
                    Console.WriteLine("\nResults:");
                    Console.WriteLine($"Standard format (MMMM d, yyyy) : {date:MMMM d, yyyy}");
                    Console.WriteLine($"Month name                   : {date:MMMM}");
                    Console.WriteLine($"Day of month                 : {date.Day}");
                    Console.WriteLine($"Month number                 : {date.Month}");
                    Console.WriteLine($"Day of week                  : {date.DayOfWeek}");
                    Console.WriteLine($"Day of year                  : {date.DayOfYear}");
                    Console.WriteLine($"Quarter                      : {(date.Month + 2) / 3}");

                    // Номер недели в году (используется правило FirstDay и понедельник как первый день недели)
                    int weekNumber = currentCulture.Calendar.GetWeekOfYear(
                        date,
                        CalendarWeekRule.FirstDay,
                        DayOfWeek.Monday);
                    Console.WriteLine($"Week number (FirstDay, Monday): {weekNumber}");

                    // Дополнительно: можно вывести номер недели по стандарту ISO 8601 (правило FirstFourDayWeek)
                    int weekNumberIso = currentCulture.Calendar.GetWeekOfYear(
                        date,
                        CalendarWeekRule.FirstFourDayWeek,
                        DayOfWeek.Monday);
                    Console.WriteLine($"Week number (ISO 8601)        : {weekNumberIso}");

                    // Запрос на продолжение работы
                    Console.Write("\nDo you want to continue? (Y/N): ");
                    string response = Console.ReadLine().Trim().ToUpper();
                    choice = (response == "Y") ? MenuChoice.Continue : MenuChoice.Exit;
                }
                catch (Exception caught)
                {
                    Console.WriteLine($"\nError: {caught.Message}");

                    // После ошибки также спрашиваем, хочет ли пользователь попробовать снова
                    Console.Write("An error occurred. Do you want to try again? (Y/N): ");
                    string response = Console.ReadLine().Trim().ToUpper();
                    choice = (response == "Y") ? MenuChoice.Continue : MenuChoice.Exit;
                }

                Console.WriteLine(); // Пустая строка для разделения итераций
            }

            Console.WriteLine("Program terminated. Press any key to exit...");
            Console.ReadKey();

        }
    }
}
