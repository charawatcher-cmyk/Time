using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Time_
{
    internal class Program
    {
        static int CheckMonth()
        {
            Console.Write("Місяць: ");
            int month = Convert.ToInt32(Console.ReadLine());

            while (month < 1 || month > 12)
            {
                Console.WriteLine("Помилка! Введіть місяць від 1 до 12.");
                Console.Write("Місяць: ");
                month = Convert.ToInt32(Console.ReadLine());
            }

            return month;
        }
        static int CheckDay(int year, int month)
        {
            Console.Write("День: ");
            int day = Convert.ToInt32(Console.ReadLine());

            int daysInMonth = DateTime.DaysInMonth(year, month);

            while (day < 1 || day > daysInMonth)
            {
                Console.WriteLine("Помилка! У цьому місяці немає такого дня.");
                Console.Write("День: ");
                day = Convert.ToInt32(Console.ReadLine());
            }

            return day;
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            DateTime date= DateTime.Now;
            Console.WriteLine(date.ToString("dddd d MMMM y, m хв"));
            Console.WriteLine("Введіть свою дату народження(цифрами):");
            Console.WriteLine("Рік: ");
            int year = Convert.ToInt32(Console.ReadLine());
            while (year < date.Year - 150 || year > date.Year)
            {
                Console.WriteLine("Помилка! Неправильний рік.");
                Console.WriteLine("Рік: ");
                 year = Convert.ToInt32(Console.ReadLine());
            }
            int month=CheckMonth();
            int day = CheckDay(year, month);
            DateTime birthday = new DateTime(year, month, day);
            int age = date.Year - birthday.Year;
            if (date < birthday.AddYears(age))
            {
                age--;
            }
            int months = (date.Year - birthday.Year) * 12 + date.Month - birthday.Month;
            if (date.Day < birthday.Day)
            {
                months--;
            }
            Console.WriteLine("Ваш вік: " + age + " років");
            Console.WriteLine("Ви прожили приблизно " + months + " місяців");


            Console.WriteLine();
            DateTime myDate= new DateTime(2010, 09, 22);
            TimeSpan livedTime = date - myDate;
             double seconds = livedTime.TotalSeconds;
            Console.WriteLine();
            Console.WriteLine("Я прожила приблизно: " + seconds+ " секунд");
            Console.WriteLine();
            Console.WriteLine("Введіть будь-яку дату:");

            Console.Write("Рік: ");
            int year2 = Convert.ToInt32(Console.ReadLine());
            while(year2 <= 0)
            {
                Console.WriteLine("Неправильно введений рік. введіть рік більше за 0");
                Console.Write("Рік: ");
                 year2 = Convert.ToInt32(Console.ReadLine());
            }


            int month2 = CheckMonth();
            int day2 = CheckDay(year2, month2);

            DateTime date2 = new DateTime(year2, month2, day2);

            Console.WriteLine("Це : " + date.ToString("dddd"));
            TimeSpan currentTime = new TimeSpan(8, 30, 0); 
            TimeSpan lessonTime = TimeSpan.FromMinutes(45);
            TimeSpan shortBreak = TimeSpan.FromMinutes(15);
            TimeSpan longBreak = TimeSpan.FromMinutes(40);
            Console.WriteLine();


            for (int i = 1; i <= 7; i++)
            {
                Console.WriteLine(i + " урок починається о " + currentTime);
                currentTime += lessonTime;
                if (i == 4)
                {
                    currentTime += longBreak; 
                }
                else
                {
                    currentTime += shortBreak; 
                }

            }

        }
    }
}
