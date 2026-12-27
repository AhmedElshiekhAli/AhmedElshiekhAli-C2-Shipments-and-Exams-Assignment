using System.Globalization;
using System.Text;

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
        static DateTime UtcOrigin2(DateOnly date, TimeOnly time, TimeZoneInfo zone)
        {
            DateTime localAtZone = date.ToDateTime(time, DateTimeKind.Unspecified);
            DateTime utcAtZone = TimeZoneInfo.ConvertTimeToUtc(localAtZone, zone);
            return utcAtZone;
        }
        static bool DayISWork(string center, DayOfWeek day)
        {
            return center.Trim().ToLowerInvariant() switch
            {
                "cairo" => day >= DayOfWeek.Sunday && day <= DayOfWeek.Thursday,
                "berlin" => day >= DayOfWeek.Monday && day <= DayOfWeek.Friday,
                "dubai" => day >= DayOfWeek.Monday && day <= DayOfWeek.Saturday,
                _ => false
            };
        }
        static DateTime UtcOrigin(DateTime date, TimeZoneInfo zone)
        {
            DateTime utc = TimeZoneInfo.ConvertTimeToUtc(date, zone);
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
        static string ConDateTime(string center)
        {
            return center.Trim().ToLowerInvariant() switch
            {
                "berlin" => "Europe/Berlin",
                "cairo" => "Africa/Cairo",
                "dubai" => "Asia/Dubai",
                _ => throw new ArgumentException("Unknown center.")
            };
        }
        static bool isvalidutc(TimeZoneInfo destinationZone, DateTime deadline)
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
            StringBuilder dailyList = new StringBuilder();
            int totalShipments = 0;

            int scheduledCount = 0;
            int inTransitCount = 0;
            int overdueCount = 0;
            int deliveredOnTimeCount = 0;
            int deliveredLateCount = 0;
            int deliveredCount = 0;
            TimeSpan totalTripTime = TimeSpan.Zero;

            while (true)
            {
                bool check = true;
                string resultShepRef = "";
                string? shep_ref;
                while (true)
                {
                    if (check) Console.Write("Shipment reference: ");
                    else
                    {
                        Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
                        Console.Write("Shipment reference: ");
                    }
                    //SH-1234
                    shep_ref = Console.ReadLine() ?? "";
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
                    name.Clear();
                    name.Append(Console.ReadLine());
                    if (isDigit(name))
                    {
                        checkName = false;
                        continue;
                    }
                    string[] names = name.ToString().Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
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
                        origin = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                        if (isDigit2(origin) || origin is not ("berlin" or "cairo" or "dubai"))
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
                        destination = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                        if (isDigit2(destination) || destination == origin || destination is not ("berlin" or "cairo" or "dubai"))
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
                        category = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                        if (isDigit2(category) || !Category(category))
                        {
                            checkCategory = false;
                            continue;
                        }
                        break;
                    }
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
                string normlizeddes = destination.Trim().ToLowerInvariant();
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
                TimeOnly timedes = normlizeddes switch
                {
                    "cairo" => closeCairo,
                    "berlin" => closeBerlin,
                    _ => closeDubai
                };
                DateTime Dedline = current.ToDateTime(timedes, DateTimeKind.Unspecified);
                if (!isvalidutc(destinationZone, Dedline))
                    throw new ArgumentException("Deadline time is invalid or ambiguous.");
                DateTime deadlineUtc = DateTime.SpecifyKind(
                    TimeZoneInfo.ConvertTimeToUtc(Dedline, destinationZone),
                    DateTimeKind.Utc
                );
                //-----------
                bool isDelivered;
                while (true)
                {
                    Console.Write("Delivered? (Y/N): ");
                    string ans = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
                    if (ans == "Y") { isDelivered = true; break; }
                    if (ans == "N") { isDelivered = false; break; }
                    Console.WriteLine("Please enter Y or N.");
                }

                DateTime? deliveredDestLocal = null;
                DateTime? deliveredUtc = null;

                if (isDelivered)
                {
                    while (true)
                    {
                        Console.Write("Actual delivery (yyyy-MM-dd HH:mm): ");
                        string input = (Console.ReadLine() ?? "").Trim();

                        if (!DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm",
                                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDel))
                        {
                            Console.WriteLine("Invalid date or time.");
                            continue;
                        }

                        if (destinationZone.IsInvalidTime(parsedDel) || destinationZone.IsAmbiguousTime(parsedDel))
                        {
                            Console.WriteLine("Delivery time is not possible.");
                            continue;
                        }

                        DateTime candidateUtc = DateTime.SpecifyKind(
                            TimeZoneInfo.ConvertTimeToUtc(parsedDel, destinationZone),
                            DateTimeKind.Utc
                        );

                        if (candidateUtc < finalDispatchTime || candidateUtc > DateTime.UtcNow)
                        {
                            Console.WriteLine("Delivery time is not possible.");
                            continue;
                        }

                        deliveredDestLocal = parsedDel;
                        deliveredUtc = candidateUtc;
                        break;
                    }
                }
                string status;
                if (deliveredUtc.HasValue)
                {
                    status = deliveredUtc.Value <= deadlineUtc ? "Delivered on Time" : "Delivered Late";
                }
                else
                {
                    DateTime nowUtc = DateTime.UtcNow;
                    if (nowUtc < finalDispatchTime)
                        status = "Scheduled";
                    else if (nowUtc <= deadlineUtc)
                        status = "In Transit";
                    else
                        status = "Overdue";
                }
                string? tripTimeText = null;
                if (deliveredUtc.HasValue)
                {
                    TimeSpan trip = deliveredUtc.Value - finalDispatchTime;

                    string dayPart = trip.Days == 1 ? "1 day" : $"{trip.Days} days";
                    string hourPart = trip.Hours == 1 ? "1 hour" : $"{trip.Hours} hours";
                    string minPart = trip.Minutes == 1 ? "1 minute" : $"{trip.Minutes} minutes";

                    tripTimeText = $"{dayPart}, {hourPart}, {minPart}";
                }

                string originDisplay = char.ToUpper(normalizedOrigin[0]) + normalizedOrigin.Substring(1);
                string destDisplay = char.ToUpper(normlizeddes[0]) + normlizeddes.Substring(1);
                string categoryDisplay = string.Join(" ", normalizedCategory.Split(' ').Select(w => char.ToUpper(w[0]) + w.Substring(1)));

                const int width = 17;
                const string sep = "========================================";
                StringBuilder report = new StringBuilder();
                report.AppendLine(sep);
                report.AppendLine("SHIPMENT REPORT");
                report.AppendLine(sep);
                report.AppendLine($"{"Reference".PadRight(width)}: {resultShepRef}");
                report.AppendLine($"{"Customer".PadRight(width)}: {name}");
                report.AppendLine($"{"Route".PadRight(width)}: {originDisplay} to {destDisplay}");
                report.AppendLine($"{"Category".PadRight(width)}: {categoryDisplay}");
                report.AppendLine($"{"Registered".PadRight(width)}: {dateTime:yyyy-MM-dd HH:mm} ({originDisplay})");
                report.AppendLine($"{"Dispatch".PadRight(width)}: {originDispatchLocal:yyyy-MM-dd HH:mm} ({originDisplay})");
                report.AppendLine($"{"Dispatch UTC".PadRight(width)}: {finalDispatchTime:yyyy-MM-dd HH:mm} UTC");
                report.AppendLine($"{"Destination Time".PadRight(width)}: {destDispatchLocal:yyyy-MM-dd HH:mm} ({destDisplay})");
                report.AppendLine($"{"Deadline".PadRight(width)}: {Dedline:yyyy-MM-dd HH:mm} ({destDisplay})");
                if (deliveredUtc.HasValue && deliveredDestLocal.HasValue)
                {
                    report.AppendLine($"{"Delivered".PadRight(width)}: {deliveredDestLocal.Value:yyyy-MM-dd HH:mm} ({destDisplay})");
                    report.AppendLine($"{"Trip Time".PadRight(width)}: {tripTimeText}");
                }
                else
                {
                    report.AppendLine($"{"Delivered".PadRight(width)}: not delivered yet");
                }
                report.AppendLine($"{"Status".PadRight(width)}: {status}");
                report.Append(sep);
                Console.WriteLine(report.ToString());

                totalShipments++;

                switch (status)
                {
                    case "Scheduled":
                        scheduledCount++;
                        break;
                    case "In Transit":
                        inTransitCount++;
                        break;
                    case "Overdue":
                        overdueCount++;
                        break;
                    case "Delivered on Time":
                        deliveredOnTimeCount++;
                        break;
                    case "Delivered Late":
                        deliveredLateCount++;
                        break;
                }

                if (deliveredUtc.HasValue)
                {
                    deliveredCount++;
                    totalTripTime += (deliveredUtc.Value - finalDispatchTime);
                }

                dailyList.AppendLine(
                    $"{totalShipments}. {resultShepRef} | {name} | {originDisplay} to {destDisplay} | {status}"
                );

                string again;
                while (true)
                {
                    Console.Write("Process another shipment? (Y/N): ");
                    again = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
                    if (again is "Y" or "N") break;
                    Console.WriteLine("Please enter Y or N.");
                }
                if (again == "N") break;
            }

            dailyList.Insert(0, $"SHIPMENTS TODAY: {totalShipments}{Environment.NewLine}");
            const int summaryWidth = 18;
            dailyList.AppendLine();
            dailyList.AppendLine($"{"Scheduled".PadRight(summaryWidth)}: {scheduledCount}");
            dailyList.AppendLine($"{"In Transit".PadRight(summaryWidth)}: {inTransitCount}");
            dailyList.AppendLine($"{"Overdue".PadRight(summaryWidth)}: {overdueCount}");
            dailyList.AppendLine($"{"Delivered on Time".PadRight(summaryWidth)}: {deliveredOnTimeCount}");
            dailyList.AppendLine($"{"Delivered Late".PadRight(summaryWidth)}: {deliveredLateCount}");

            string avgText;
            if (deliveredCount > 0)
            {
                TimeSpan avgTrip = TimeSpan.FromTicks(totalTripTime.Ticks / deliveredCount);
                string d = avgTrip.Days == 1 ? "1 day" : $"{avgTrip.Days} days";
                string h = avgTrip.Hours == 1 ? "1 hour" : $"{avgTrip.Hours} hours";
                string m = avgTrip.Minutes == 1 ? "1 minute" : $"{avgTrip.Minutes} minutes";
                avgText = $"{d}, {h}, {m}";
            }
            else
            {
                avgText = "N/A";
            }
            dailyList.AppendLine($"{"Average trip time".PadRight(summaryWidth)}: {avgText}");

            Console.WriteLine();
            Console.WriteLine(dailyList.ToString());
        }
    }
}