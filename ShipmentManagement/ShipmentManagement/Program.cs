namespace ShipmentManagement
{
    internal class Program
    {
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
                    string? shep_ref= Console.ReadLine();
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
                
            }
        }
    }
}
