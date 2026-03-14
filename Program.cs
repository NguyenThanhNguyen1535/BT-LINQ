using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ma sinh vien : 2415053122331");
        Console.WriteLine("Name : Nguyen Thanh Nguyen");
        Console.WriteLine("Class : 24T3");
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

        var squares = from n in numbers
                      select n * n;

        foreach (var n in squares)
        {
            Console.WriteLine(n);
        }
    }
}