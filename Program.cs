internal class Program
{
    static void Main(string[] args)
    {
   

        int age = 100;

        Console.WriteLine("Från början");
        Console.WriteLine("Age: " + age);

        method1(ref age);

        Console.WriteLine("Efter metodanrop");
        Console.WriteLine("Age: " + age);

        double kvot = 0;

        bool delning = FörsökDela(3, 4, out kvot);
        if (delning)
        {
            Console.WriteLine("Lyckad delning och kvoten är " + kvot);
        }
        else
        {
            Console.WriteLine("Misslyckad delning");
        }

        Console.WriteLine("Mata in ett heltal");

        int.TryParse(Console.ReadLine(),out int result);

        Console.WriteLine(result);
    }

    static bool FörsökDela(int täljare, int nämnare, out double kvot)
    {

        //VIktigt! Tilldela ett värde till out parametern innan return
        if (nämnare == 0)
        {
            kvot = 0;

            return false;
        }
        kvot = (double)täljare / nämnare;
        return true;
    }
    //Tuple == olika värden, flera värden (bool, int)
    static (bool lyckades, int kvot) FörsökDelaNy(int täljare, int nämnare)
    {
        //Måste returnera alla värden i sin tuple
        return (true, täljare/nämnare);
    }


    static void method1(ref int val)
    {
        //Ref och in är NÄSTAN samma, båda skickar referens till var/objektet
        //MEN in är endast READ-only
        Console.WriteLine("Värdet är: " + val);
        val = 40;
    }
}


