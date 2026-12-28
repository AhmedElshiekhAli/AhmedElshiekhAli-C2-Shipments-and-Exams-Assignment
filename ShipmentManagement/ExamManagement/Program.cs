using System.Globalization;
using System.Text;

namespace ExamManagement
{
    internal class Program
    {
        static bool HasDigit(StringBuilder text)
        {
            return text.ToString().Any(char.IsDigit);
        }
        static string GetTimeZoneId(string location)
        {
            return location.Trim().ToLowerInvariant() switch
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
            bool isFirstTitleAttempt = true;
            while (true)
            {
                if (isFirstTitleAttempt)
                    Console.Write("Exam title: ");
                else
                {
                    Console.WriteLine("Title cannot be empty");
                    Console.Write("Exam title: ");
                }

                examTitle = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(examTitle))
                {
                    isFirstTitleAttempt = false;
                    continue;
                }
                break;
            }

            DateTime examStartUtc;
            TimeZoneInfo originZone;
            string originLocation = "Germany";

            while (true)
            {
                Console.Write("Registration date (yyyy-MM-dd): ");
                string? dateInput = Console.ReadLine()?.Trim();
                Console.Write("Registration time (HH:mm): ");
                string? timeInput = Console.ReadLine()?.Trim();

                string combinedDateTime = $"{dateInput} {timeInput}";
                if (!DateTime.TryParseExact(combinedDateTime, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedOriginStart))
                {
                    Console.WriteLine("Invalid date or time.");
                    continue;
                }

                originZone = TimeZoneInfo.FindSystemTimeZoneById(GetTimeZoneId(originLocation));
                if (originZone.IsInvalidTime(parsedOriginStart))
                {
                    Console.WriteLine("This time does not exist. Enter another time.");
                    continue;
                }
                if (originZone.IsAmbiguousTime(parsedOriginStart))
                {
                    Console.WriteLine("This time happens twice.Enter another time.");
                    continue;
                }

                examStartUtc = TimeZoneInfo.ConvertTimeToUtc(parsedOriginStart, originZone);
                break;
            }

            TimeSpan examDuration = TimeSpan.FromMinutes(480);
            while (true)
            {
                Console.Write("Duration in minutes (1-480): ");
                string? durationInput = Console.ReadLine();

                if (!int.TryParse(durationInput, out int durationMinutes) || durationMinutes < 1 || durationMinutes > 480)
                {
                    Console.WriteLine("Invalid duration");
                    continue;
                }

                examDuration = TimeSpan.FromMinutes(durationMinutes);
                break;
            }

            DateTime examEndUtc = examStartUtc.Add(examDuration);
            DateTime loginOpenUtc = examStartUtc.AddMinutes(-30);
            DateTime loginCloseUtc = examStartUtc.AddMinutes(15);

            DateTime originStartLocal = TimeZoneInfo.ConvertTimeFromUtc(examStartUtc, originZone);
            DateTime originEndLocal = TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, originZone);

            Console.WriteLine($"{"Exam",-14}: {examTitle.Trim()}");
            Console.WriteLine($"{"Germany",-14}: {originStartLocal:yyyy-MM-dd HH:mm} to {originEndLocal:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"{"UTC",-14}: {examStartUtc:yyyy-MM-dd HH:mm} to {examEndUtc:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"{"Login opens",-14}: {loginOpenUtc:yyyy-MM-dd HH:mm} UTC");
            Console.WriteLine($"{"Login closes",-14}: {loginCloseUtc:yyyy-MM-dd HH:mm} UTC");

            string answerKey = "";
            bool isFirstAnswerAttempt = true;
            while (true)
            {
                if (isFirstAnswerAttempt)
                    Console.Write("Answer key: ");
                else
                {
                    Console.WriteLine("Invalid answer key. Use the letters A to D only.");
                    Console.Write("Answer key: ");
                }

                string? rawAnswerKey = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(rawAnswerKey))
                {
                    isFirstAnswerAttempt = false;
                    continue;
                }

                string sanitizedKey = new string(rawAnswerKey.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();
                if (sanitizedKey.Length == 0 || sanitizedKey.Any(c => c < 'A' || c > 'D'))
                {
                    isFirstAnswerAttempt = false;
                    continue;
                }

                answerKey = sanitizedKey;
                break;
            }

            StringBuilder candidateName = new StringBuilder();
            bool isFirstNameAttempt = true;
            while (true)
            {
                if (isFirstNameAttempt)
                    Console.Write("Customer name: ");
                else
                {
                    Console.WriteLine("Invalid name. Use letters and spaces only.");
                    Console.Write("Customer name: ");
                }

                string? rawName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(rawName))
                {
                    isFirstNameAttempt = false;
                    continue;
                }

                candidateName.Clear();
                candidateName.Append(rawName.Trim());
                if (HasDigit(candidateName))
                {
                    isFirstNameAttempt = false;
                    continue;
                }

                string[] nameParts = candidateName.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < nameParts.Length; i++)
                {
                    nameParts[i] = char.ToUpperInvariant(nameParts[i][0]) + nameParts[i][1..].ToLowerInvariant();
                }

                candidateName.Clear();
                candidateName.Append(string.Join(" ", nameParts));
                break;
            }

            int locationChoice = 0;
            while (true)
            {
                Console.Write("Location (1 Germany, 2 Egypt, 3 UAE, 4 New York): ");
                string? locationInput = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(locationInput) || !int.TryParse(locationInput, out locationChoice) || locationChoice < 1 || locationChoice > 4)
                {
                    Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
                    continue;
                }
                break;
            }

            string candidateLocation = locationChoice switch
            {
                1 => "Germany",
                2 => "Egypt",
                3 => "UAE",
                _ => "New York"
            };

            string candidateZoneId = GetTimeZoneId(candidateLocation);
            TimeZoneInfo candidateZone = TimeZoneInfo.FindSystemTimeZoneById(candidateZoneId);

            DateTimeOffset utcStartOffset = new DateTimeOffset(DateTime.SpecifyKind(examStartUtc, DateTimeKind.Utc), TimeSpan.Zero);
            DateTimeOffset utcEndOffset = new DateTimeOffset(DateTime.SpecifyKind(examEndUtc, DateTimeKind.Utc), TimeSpan.Zero);

            DateTimeOffset candidateExamStart = TimeZoneInfo.ConvertTime(utcStartOffset, candidateZone);
            DateTimeOffset candidateExamEnd = TimeZoneInfo.ConvertTime(utcEndOffset, candidateZone);

            Console.WriteLine($"Local exam start: {candidateExamStart:yyyy-MM-dd HH:mm zzz}");
            Console.WriteLine($"Local exam end  : {candidateExamEnd:yyyy-MM-dd HH:mm zzz}");

            // -------------------- Task 13: Local login time --------------------
            DateTimeOffset loginOpensLocal = candidateExamStart.AddMinutes(-30);
            DateTimeOffset loginClosesLocal = candidateExamStart.AddMinutes(15);

            DateTimeOffset loginLocal;
            while (true)
            {
                Console.Write("Local login time (yyyy-MM-dd HH:mm): ");
                string? loginInput = Console.ReadLine()?.Trim();

                if (!DateTime.TryParseExact(loginInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedLoginLocal))
                {
                    Console.WriteLine("Invalid date or time.");
                    continue;
                }

                if (candidateZone.IsInvalidTime(parsedLoginLocal))
                {
                    Console.WriteLine("This time does not exist. Enter another time.");
                    continue;
                }

                if (candidateZone.IsAmbiguousTime(parsedLoginLocal))
                {
                    Console.WriteLine("This time happens twice.Enter another time.");
                    continue;
                }

                loginLocal = new DateTimeOffset(parsedLoginLocal, candidateZone.GetUtcOffset(parsedLoginLocal));
                break;
            }

            bool isLoginAccepted = false;
            DateTimeOffset effectiveStart = candidateExamStart;

            if (loginLocal < loginOpensLocal)
            {
                Console.WriteLine("Rejected: too early");
            }
            else if (loginLocal < candidateExamStart)
            {
                isLoginAccepted = true;
                int waitMinutes = (int)(candidateExamStart - loginLocal).TotalMinutes;
                effectiveStart = candidateExamStart;
                Console.WriteLine($"Accepted, wait {waitMinutes} minutes");
            }
            else if (loginLocal == candidateExamStart)
            {
                isLoginAccepted = true;
                effectiveStart = candidateExamStart;
                Console.WriteLine("Accepted on time");
            }
            else if (loginLocal <= loginClosesLocal && loginLocal <= candidateExamEnd)
            {
                isLoginAccepted = true;
                int lateMinutes = (int)(loginLocal - candidateExamStart).TotalMinutes;
                effectiveStart = loginLocal;
                Console.WriteLine($"Accepted late by {lateMinutes} minutes");
            }
            else
            {
                Console.WriteLine("Rejected: too late");
            }

            if (isLoginAccepted)
            {
                int availableMinutes = (int)(candidateExamEnd - effectiveStart).TotalMinutes;
                Console.WriteLine($"Available exam time: {availableMinutes} minutes");
            }
            if (isLoginAccepted)
            {
                int availableMinutes = (int)(candidateExamEnd - effectiveStart).TotalMinutes;
                Console.WriteLine($"Available exam time: {availableMinutes} minutes");

                
                DateTimeOffset submissionLocal;
                while (true)
                {
                    Console.Write("Local submission time (yyyy-MM-dd HH:mm): ");
                    string? submissionInput = Console.ReadLine()?.Trim();

                    if (!DateTime.TryParseExact(submissionInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedSubmission))
                    {
                        Console.WriteLine("Invalid date or time.");
                        continue;
                    }

                    if (candidateZone.IsInvalidTime(parsedSubmission))
                    {
                        Console.WriteLine("This time does not exist. Enter another time.");
                        continue;
                    }

                    if (candidateZone.IsAmbiguousTime(parsedSubmission))
                    {
                        Console.WriteLine("This time happens twice.Enter another time.");
                        continue;
                    }

                    submissionLocal = new DateTimeOffset(parsedSubmission, candidateZone.GetUtcOffset(parsedSubmission));
                    break;
                }

                if (submissionLocal < effectiveStart)
                {
                    Console.WriteLine("Rejected: submitted before exam start");
                }
                else if (submissionLocal <= candidateExamEnd)
                {
                    int usedMinutes = (int)(submissionLocal - effectiveStart).TotalMinutes;
                    Console.WriteLine($"Accepted submission (used {usedMinutes} minutes)");
                }
                else
                {
                    int lateByMinutes = (int)(submissionLocal - candidateExamEnd).TotalMinutes;
                    Console.WriteLine($"Rejected: submitted {lateByMinutes} minutes after exam end");
                }
                StringBuilder dailySummary = new StringBuilder();
                int totalCandidates = 0;
                int acceptedCount = 0;
                int rejectedCount = 0;
                int passedCount = 0;
                int failedCount = 0;
                int invalidSubmissionCount = 0;
                List<double> scoredValues = new List<double>();
                dailySummary.Insert(0, $"CANDIDATES TODAY: {totalCandidates}\n");
                Console.WriteLine(dailySummary.ToString().TrimEnd());

                Console.WriteLine($"{"Accepted",-20}: {acceptedCount}");
                Console.WriteLine($"{"Rejected",-20}: {rejectedCount}");
                Console.WriteLine($"{"Passed",-20}: {passedCount}");
                Console.WriteLine($"{"Failed",-20}: {failedCount}");
                Console.WriteLine($"{"Invalid submission",-20}: {invalidSubmissionCount}");

                if (scoredValues.Count == 0)
                {
                    Console.WriteLine($"{"Average score",-20}: N/A");
                    Console.WriteLine($"{"Highest score",-20}: N/A");
                }
                else
                {
                    Console.WriteLine($"{"Average score",-20}: {scoredValues.Average():F2}%");
                    Console.WriteLine($"{"Highest score",-20}: {scoredValues.Max():F2}%");
                }
            }
        }
    }
}