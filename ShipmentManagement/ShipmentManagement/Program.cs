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
        static void Main(string[] args)
        {
            while (true)
            {
               
                bool check = true;
                string resultShepRef = "";
                while (true)
                {
                    if (check) Console.Write("Shipment reference: ");
                    else {
                        Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
                        Console.Write("Shipment reference: ");
                    };
                    //SH-1234
                    string? shep_ref= Console.ReadLine()??"";
                    shep_ref = shep_ref.Trim();
                    string refChar = "", refDig = "";
                    for (int i = 0; i < shep_ref.Length; i++)
                    {
                        if (shep_ref[i] >= '0' && shep_ref[i]<='9')
                        {
                            refDig += shep_ref[i];
                        }
                        else
                        {
                            refChar += shep_ref[i];
                        }
                    }
                    refChar = refChar.ToUpper();
                    if (refChar == "SH-" && refDig.All(char.IsDigit)&&refDig.Length==4)
                    {
                        resultShepRef = refChar + refDig;
                        break;
                    }
                    else
                    {
                        check = false;
                    }

                }
                StringBuilder name=new StringBuilder();
                bool checkName = true;
                while (true)
                {
                    if(checkName){ Console.Write("Customer name: "); }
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
                    bool checkOrigin=true, checkDestination=true,checkCategory=true;
                    while (true)
                    {
                        if(checkOrigin) Console.Write("Enter Origin Berlin, Cairo or Dubai.: ");
                        else
                        {
                            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
                            Console.WriteLine("Origin: ");
                        }
                        origin=Console.ReadLine()??"";
                        origin=origin.ToLower();
                        if (isDigit2(origin))
                        {
                            checkOrigin = false;
                            continue;
                        }
                        break;
                    }
                    while (true)
                    {
                        if(checkDestination)
                        {
                            countery(origin);
                        }
                        else
                        {
                            Console.WriteLine("Destination must be different from origin");
                            countery(origin);
                        }
                        destination = Console.ReadLine() ?? "";
                        destination=destination.ToLower();
                        if (isDigit2(destination) || destination == origin)
                        {
                            checkDestination=false;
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
                        category=category.ToLower();
                        if (isDigit2(category)|| !Category(category))
                        {
                            checkCategory = false;
                            continue;
                        }
                        break;
                    }
                    origin = char.ToUpper(origin[0]) + origin.Substring(1).ToLower();
                    destination = char.ToUpper(destination[0]) + destination.Substring(1).ToLower();
                    category = char.ToUpper(category[0]) + category.Substring(1).ToLower();
                    break;
                }
                DateTime dateTime;
                while (true)
                {
                    Console.Write("Registration date (yyyy-MM-dd): ");
                    string? Date = Console.ReadLine();
                    Console.Write("Registration time (HH:mm): ");
                    string? Time = Console.ReadLine();
                    Date = Date.Trim();
                    Time = Time.Trim();
                    string result = Date + " " + Time;
                    if(!DateTime.TryParseExact(result,"yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out DateTime newDateTime))
                    {
                        Console.WriteLine("Invalid date or time.");
                        continue;
                    }
                    TimeZoneInfo zone=TimeZoneInfo.FindSystemTimeZoneById(ConDateTime(origin));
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
                
            }
        }
    }
}
