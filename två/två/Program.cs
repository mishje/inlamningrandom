using System;
class Program
{
    static void Main(string[] args)
    {
        Random slump = new Random();
        int slumptal = 0;
        Console.Write("Hur många färger vill du slumpa fram?: ");
        int ant = int.Parse(Console.ReadLine());
        string[] färg = { "Grön", "Gul", "Blå", "Svart", "Röd", "Vit", "Orange", "Lila", "Rosa", "Brun" };
        for(int i = 0; i<ant; i++)
        {
            slumptal = slump.Next(färg.Length);
            Console.WriteLine("Färg " + (i + 1) + ": " + färg[slumptal]);
        }
    }
}