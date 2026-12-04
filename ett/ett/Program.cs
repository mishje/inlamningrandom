using System;
class Program
{
    static void Main(string[] args)
    {
        Random r = new Random();
        int hs = 0;
        int win = 0;
        Console.Write("Hur många spelare är med?: ");
        int ant = int.Parse(Console.ReadLine());
        int[] spelare = new int[ant];
        for (int i = 0; i < spelare.Length; i++)
        {
            spelare[i] = r.Next(101);
            Console.WriteLine($"Spelare {i + 1} fick {spelare[i]} poäng.");

            if(spelare[i] > hs)
            {
                hs = spelare[i];
                win = i + 1;
            }
        }
        Console.WriteLine($"Spelare {win} vann med {hs} poäng!");
        
    }
}