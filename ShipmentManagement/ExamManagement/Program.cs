using System.Globalization;

namespace ExamManagement
{
    internal class Program
    {
        static string ConDateTime(string center)
        {
            return center.Trim().ToLowerInvariant() switch
            {
                "germany" => "Europe/Berlin",
                "egypt" => "Africa/Cairo",
                "uae" => "Asia/Dubai",
                _ => "America/New_York"
            };
        }
        static void Main(string[] args)
        {
            string? examTitle;
            bool checkexamTitle = true;
            while (true)
            {

                if(checkexamTitle)Console.Write("Exam title: ");
                else
                {
                    Console.WriteLine("Title cannot be empty");
                    Console.Write("Exam title: ");
                }
                examTitle = Console.ReadLine();
                if(string.IsNullOrWhiteSpace(examTitle))
                {
                    checkexamTitle = false;
                    continue;
                }
                break;
            }
            DateTime opendateTime;
            TimeZoneInfo zone;
            string origin = "Germany";
            while (true)
            {
                Console.Write("Registration date (yyyy-MM-dd): ");
                string? Date = Console.ReadLine();
                Console.Write("Registration time (HH:mm): ");
                string? Time = Console.ReadLine();
                Date = Date?.Trim();
                Time = Time?.Trim();
                string result = Date + " " + Time;
                if (!DateTime.TryParseExact(result, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newDateTime))
                {
                    Console.WriteLine("Invalid date or time.");
                    continue;
                }
                zone = TimeZoneInfo.FindSystemTimeZoneById(ConDateTime(origin));
                if (zone.IsInvalidTime(newDateTime))
                {
                    Console.WriteLine("This time does not exist. Enter another time.");
                    continue;
                }
                if (zone.IsAmbiguousTime(newDateTime))
                {
                    Console.WriteLine("This time happens twice.Enter another time.");
                    continue;
                }
                opendateTime = newDateTime;
                break;
            }
            opendateTime=TimeZoneInfo.ConvertTimeToUtc(opendateTime,zone);
            DateTime loginOpens=opendateTime;
            Console.WriteLine(opendateTime.Kind);
            TimeSpan duration= TimeSpan.FromMinutes(480);
            while (true)
            {
                Console.Write("Duration in minutes (1-480): ");
                string? dur= Console.ReadLine();

                if (!int.TryParse(dur, out int resultDur) || resultDur < 1 || resultDur > 480)
                {
                    Console.WriteLine("Invalid duration");
                    continue;
                }
                TimeSpan dur2 = TimeSpan.FromMinutes(resultDur);
                duration = dur2;
                break;
            }
            DateTime endExamUtc = opendateTime.Add(duration);
            DateTime loginopenutc=opendateTime.AddMinutes(-30);
            DateTime loginendutc = opendateTime.AddMinutes(15);
            DateTime germanyEnd = TimeZoneInfo.ConvertTimeFromUtc(endExamUtc, zone);
            DateTime germanyStart = TimeZoneInfo.ConvertTimeFromUtc(opendateTime, zone);
            Console.WriteLine($"{"Exam",-14}: {examTitle.Trim()}");
            Console.WriteLine($"{"Germany",-14}: {germanyStart:yyyy-MM-dd HH:mm} to {germanyEnd:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"{"UTC",-14}: {opendateTime:yyyy-MM-dd HH:mm} to {endExamUtc:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"{"Login opens",-14}: {loginopenutc:yyyy-MM-dd HH:mm} UTC");
            Console.WriteLine($"{"Login closes",-14}: {loginendutc:yyyy-MM-dd HH:mm} UTC");

        }
    }
}
