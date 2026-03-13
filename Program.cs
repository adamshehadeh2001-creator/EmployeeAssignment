// See https://aka.ms/new-console-template for more information
using System;
using System.IO;

class Program
{
    static void Main()
    {
        string[] lines = File.ReadAllLines("employee.txt");

        foreach (string line in lines)
        {
            string[] p = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string type = p[0];
            int number = int.Parse(p[1]);
            string first = p[2];
            string last = p[3];

            double pay = 0;

            if (type == "S")
                pay = double.Parse(p[4]) / 52;

            if (type == "H")
                pay = double.Parse(p[4]) * double.Parse(p[5]);

            if (type == "C")
                pay = (double.Parse(p[4]) / 52) + (double.Parse(p[6]) * double.Parse(p[5]));

            if (type == "P")
                pay = double.Parse(p[4]) * int.Parse(p[5]);

            Console.WriteLine(number + " " + first + " " + last + " Weekly Pay: " + pay.ToString("F2"));
        }
    }
}