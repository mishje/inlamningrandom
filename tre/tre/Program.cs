using System;
class Program
{
    static void Main(string[] args)
    {
        Random slump = new Random();
        Console.Write("Hur många dagar vill du simulera?: ");
        Console.WriteLine("");
        int ant = int.Parse(Console.ReadLine());
        int[] temp = new int[ant];
        for(int i = 0; i < temp.Length; i++)
        {
            temp[i] = slump.Next(-20, 41);
            Console.WriteLine("Dag " + (i+1) + ": " + temp[i]);
        }
        Console.WriteLine("Snittet över alla " + ant + " dagar är: " + temp.Average() + " Celsius.");
    }

}