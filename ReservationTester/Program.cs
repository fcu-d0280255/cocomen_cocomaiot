using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservationTester
{
    class Program
    {
        static void Main(string[] args)
        {
            List<TimeUnit> Servant = new List<TimeUnit>
            {
                new TimeUnit{ Week = 1, Hour = 9},
                new TimeUnit{ Week = 3, Hour = 13},
                new TimeUnit{ Week = 5, Hour = 15}
            };

            List<DateTime>  OutPut = new List<DateTime>();
            var NowTime = DateTime.Now;
            var EndTime = NowTime.AddDays(30);
            bool check = true;

            while (check)
            {
                foreach(var item in Servant)
                {
                    if ((int)NowTime.DayOfWeek == item.Week)
                    {
                        var temp = new DateTime(NowTime.Year, NowTime.Month, NowTime.Day, item.Hour, 0, 0);
                        OutPut.Add(temp);
                        string tempstring = temp.ToString("yyyyMMddHH");
                        int Year = Int32.Parse(tempstring.Substring(0, 4));
                        int Month = Int32.Parse(tempstring.Substring(4, 2));
                        int Day = Int32.Parse(tempstring.Substring(6, 2));
                        int Hour = Int32.Parse(tempstring.Substring(8, 2));
                        Console.WriteLine(tempstring);
                        Console.WriteLine("Year : " + Year);
                        Console.WriteLine("Month : " + Month);
                        Console.WriteLine("Day : " + Day);
                        Console.WriteLine("Hour : " + Hour);
                        Console.WriteLine("--------------------------------------");

                    }
                }

                NowTime = NowTime.AddDays(1);
                if (NowTime > EndTime)
                    check = false;
            }
            Console.ReadKey();
            
        }
    }

    public class TimeUnit
    {
        public int Week { get; set; }
        public int Hour { get; set; }
    }
}
