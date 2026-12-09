using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Hur många lotter ska dras?: ");
        Random rnd = new Random();
        int ant = int.Parse(Console.ReadLine());
        int[] win = new int[ant];
        for(int i = 0;  i < ant; i++)
        {
            while(true)
            {
                int slumptal = rnd.Next(1000) + 1;
            
                if (!win.Contains(slumptal))
                {
                    win[i] = slumptal;
                    break;
                }
            }
        }
        for(int i = 0; i < ant; i++)
        {
            Console.WriteLine("Vinnare " + (i+1) + ": " + win[i]);
        }
    }
}