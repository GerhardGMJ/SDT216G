using System;
using System.Collections.Generic;
using Output.Program;


class Program
{
    // main part wher the start of system is executed
    static void Main(string[] args)
    {
        //List<Print> prints = new List<Print>();
        Print print = new Print();
        Console.WriteLine("Welcome to the structure of a C# program Demo!");

        Console.WriteLine("Enter your name: ");

        String choice = Console.ReadLine();

        Console.WriteLine($"Hello {choice}!");
        
        
        
        print.DisplayInfo();
        

    }
}


