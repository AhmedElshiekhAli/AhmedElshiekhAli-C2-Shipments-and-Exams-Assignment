using System.Globalization;
using System.Text;
using System.Timers;
using System.Xml.Linq;

namespace ShipmentManagement
{
    internal class Program
    {
        static bool isDigit(StringBuilder s)
        {
            return s.ToString().Any(char.IsDigit);
        }
        static bool isDigit2(string? s)
        {
            return s != null && s.Any(char.IsDigit);
        }
        static DateTime UtcOrigin2(DateOnly date,TimeOnly time,TimeZoneInfo zone)
        {
            DateTime localAtZone = date.ToDateTime(time, DateTimeKind.Unspecified);
            DateTime utcAtZone = TimeZoneInfo.ConvertTimeToUtc(localAtZone, zone);
            return utcAtZone;
        }
        static bool DayISWork(string origin,DayOfWeek day)
        {
            if (origin == "Cairo")
                return day >= DayOfWeek.Sunday && day <= DayOfWeek.Tuesday;
            else if (origin == "berlin")
                return day >= DayOfWeek.Monday && day <= DayOfWeek.Friday;
            else
                return day >= DayOfWeek.Monday && day <= DayOfWeek.Saturday;
        }
        static DateTime UtcOrigin(DateTime date,TimeZoneInfo zone)
        {
            DateTime utc=TimeZoneInfo.ConvertTimeToUtc(date, zone);
            return utc;
        }
        static void countery(string? con)
        {
            if (con == "cairo")
            {
                Console.Write("Destination Enter Berlin or Dubai.:");
            }
            else if (con == "berlin")
            {
                Console.Write("Destination Enter Cairo or Dubai.:");
            }
            else
            {
                Console.Write("Destination Enter Berlin, Cairo.:");
            }
        }
         
        static bool Category(string? category)
        {
            return category == "express" || category == "standard" || category == "heavy cargo";
        }
        static string ConDateTime(string con)
        {
            string s = "";
            if (con == "Berlin")
            {
                s = "Europe/Berlin";
            }
            else if(con== "Cairo")
            {
                s = "Africa/Cairo";
            }
            else
            {
                s = "Asia/Dubai";
            }
            return s;
        }
        static bool isvalidutc(TimeZoneInfo destinationZone,DateTime deadline)
        {
            if (destinationZone.IsInvalidTime(deadline) || destinationZone.IsAmbiguousTime(deadline))
                return false;

            return true;
        }
        static DateTime MoveToNextWorkingDayOpeningUtc(
                string origin,
                DateOnly currentDate,
                TimeOnly openTime,
                TimeZoneInfo zone)
        {
            string normalized = origin.Trim().ToLowerInvariant();

            DateOnly nextWorkingDate = currentDate.AddDays(1);
            while (!DayISWork(normalized, nextWorkingDate.DayOfWeek))
            {
                nextWorkingDate = nextWorkingDate.AddDays(1);
            }

            DateTime localOpening = nextWorkingDate.ToDateTime(openTime, DateTimeKind.Unspecified);

            if (zone.IsInvalidTime(localOpening) || zone.IsAmbiguousTime(localOpening))
                throw new ArgumentException("Opening time is invalid or ambiguous for the target working day.");

            return TimeZoneInfo.ConvertTimeToUtc(localOpening, zone);
        }
        static void Main(string[] args)
        {
            while (true)
            {
                bool check = true;
                string resultShepRef = "";
                while (true)
                {
                    if (check) Console.Write("Shipment reference: ");
                    else
                    {
                        Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
                        Console.Write("Shipment reference: ");
                    }
                    ;
                    //SH-1234
                    string? shep_ref = Console.ReadLine() ?? "";
                    shep_ref = shep_ref.Trim();
                    string refChar = "", refDig = "";
                    for (int i = 0; i < shep_ref.Length; i++)
                    {
                        if (shep_ref[i] >= '0' && shep_ref[i] <= '9')
                        {
                            refDig += shep_ref[i];
                        }
                        else
                        {
                            refChar += shep_ref[i];
                        }
                    }
                    refChar = refChar.ToUpper();
                    if (refChar == "SH-" && refDig.All(char.IsDigit) && refDig.Length == 4)
                    {
                        resultShepRef = refChar + refDig;
                        break;
                    }
                    else
                    {
                        check = false;
                    }

                }
                StringBuilder name = new StringBuilder();
                bool checkName = true;
                while (true)
                {
                    if (checkName) { Console.Write("Customer name: "); }
                    else
                    {
                        Console.WriteLine("Invalid name. Use letters and spaces only.");
                        Console.Write("Customer name: ");
                    }
                    name.Append(Console.ReadLine());
                    if (isDigit(name))
                    {
                        checkName = false;
                        continue;
                    }
                    name.ToString().Trim();
                    string[] names = name.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < names.Length; i++)
                    {
                        names[i] = char.ToUpper(names[i][0]) + names[i].Substring(1).ToLower();
                    }
                    name = new StringBuilder(string.Join(" ", names));
                    break;
                }
                string? origin = "", destination = "", category = "";
                while (true)
                {
                    bool checkOrigin = true, checkDestination = true, checkCategory = true;
                    while (true)
                    {
                        if (checkOrigin) Console.Write("Enter Origin Berlin, Cairo or Dubai.: ");
                        else
                        {
                            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
                            Console.WriteLine("Origin: ");
                        }
                        origin = Console.ReadLine() ?? "";
                        origin = origin.ToLower();
                        if (isDigit2(origin))
                        {
                            checkOrigin = false;
                            continue;
                        }
                        break;
                    }
                    while (true)
                    {
                        if (checkDestination)
                        {
                            countery(origin);
                        }
                        else
                        {
                            Console.WriteLine("Destination must be different from origin");
                            countery(origin);
                        }
                        destination = Console.ReadLine() ?? "";
                        destination = destination.ToLower();
                        if (isDigit2(destination) || destination == origin)
                        {
                            checkDestination = false;
                            continue;
                        }
                        break;
                    }
                    while (true)
                    {
                        if (checkCategory) Console.Write("Category (Express / Standard / Heavy Cargo): ");
                        else
                        {
                            Console.WriteLine("Unknown category.");
                            Console.Write("Category (Express / Standard / Heavy Cargo): ");
                        }
                        category = Console.ReadLine() ?? "";
                        category = category.ToLower();
                        if (isDigit2(category) || !Category(category))
                        {
                            checkCategory = false;
                            continue;
                        }
                        break;
                    }
                    //origin = char.ToUpper(origin[0]) + origin.Substring(1).ToLower();
                    //destination = char.ToUpper(destination[0]) + destination.Substring(1).ToLower();
                    //category = char.ToUpper(category[0]) + category.Substring(1).ToLower();
                    break;
                }
                DateTime dateTime;
                DateTime utcOrigin;
                TimeZoneInfo zone;
                DateTime originDispatchLocal;
                DateTime destDispatchLocal;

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
                    dateTime = newDateTime;

                    break;
                }
                utcOrigin = UtcOrigin(dateTime, zone);
                TimeOnly cutoffCairo = new TimeOnly(14, 00);
                TimeOnly cutoffBerlin = new TimeOnly(15, 00);
                TimeOnly cutoffDubai = new TimeOnly(16, 00);
                TimeOnly openCairo = new TimeOnly(09, 00);
                TimeOnly closeCairo = new TimeOnly(16, 00);
                TimeOnly openBerlin = new TimeOnly(08, 00);
                TimeOnly closeBerlin = new TimeOnly(17, 00);
                TimeOnly openDubai = new TimeOnly(08, 00);
                TimeOnly closeDubai = new TimeOnly(18, 00);
               

                string normalizedOrigin = origin.Trim().ToLowerInvariant();
                DateOnly regDate = DateOnly.FromDateTime(dateTime);

                (TimeOnly openTime, TimeOnly cutoffTime) = normalizedOrigin switch
                {
                    "cairo" => (openCairo, cutoffCairo),
                    "berlin" => (openBerlin, cutoffBerlin),
                    "dubai" => (openDubai, cutoffDubai),
                    _ => throw new ArgumentException("Unknown origin center.")
                };

                DateTime utcopen = DateTime.SpecifyKind(UtcOrigin2(regDate, openTime, zone), DateTimeKind.Utc);
                DateTime utcCutOff = DateTime.SpecifyKind(UtcOrigin2(regDate, cutoffTime, zone), DateTimeKind.Utc);
                utcOrigin = DateTime.SpecifyKind(utcOrigin, DateTimeKind.Utc);

                DateTime finalDispatchTime;

                if (DayISWork(normalizedOrigin, dateTime.DayOfWeek))
                {
                    if (utcOrigin < utcopen)
                    {
                        finalDispatchTime = utcopen;
                    }
                    else if (utcOrigin <= utcCutOff)
                    {
                        finalDispatchTime = utcOrigin;
                    }
                    else
                    {
                        finalDispatchTime = DateTime.SpecifyKind(
                            MoveToNextWorkingDayOpeningUtc(normalizedOrigin, regDate, openTime, zone),
                            DateTimeKind.Utc
                        );
                    }
                }
                else
                {
                    finalDispatchTime = DateTime.SpecifyKind(
                        MoveToNextWorkingDayOpeningUtc(normalizedOrigin, regDate, openTime, zone),
                        DateTimeKind.Utc
                    );
                }
                TimeZoneInfo destinationZone = TimeZoneInfo.FindSystemTimeZoneById(ConDateTime(destination));
                string normlizeddes=destination.Trim().ToLowerInvariant();
                originDispatchLocal = TimeZoneInfo.ConvertTimeFromUtc(finalDispatchTime, zone);
                destDispatchLocal = TimeZoneInfo.ConvertTimeFromUtc(finalDispatchTime, destinationZone);
                string normalizedCategory = category.Trim().ToLowerInvariant();
                int requiredWorkingDays = normalizedCategory switch
                {
                    "express" => 1,
                    "standard" => 3,
                    _ => 5,
                };
                DateOnly current = DateOnly.FromDateTime(destDispatchLocal);
                int countedDays = 0;
                while (countedDays < requiredWorkingDays)
                {
                    current = current.AddDays(1);
                    if (DayISWork(normlizeddes, current.DayOfWeek))
                    {
                        countedDays++;
                    }
                }
                TimeOnly timedes = destination switch
                {
                    "cairo"=>closeCairo,
                    "berlin"=>closeBerlin,
                    _=>closeDubai
                };
                DateTime Dedline = current.ToDateTime(timedes, DateTimeKind.Unspecified);

            }
        }
    }
}
