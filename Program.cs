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

        List<Student> students = new List<Student>()
        {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=6},
            new Student{Id=3, Name="Chi", Score=9},
            new Student{Id=4, Name="Dung", Score=7}
        };

        var countPass = (from s in students
                         where s.Score >= 7
                         select s).Count();

        Console.WriteLine("So sinh vien dat (Score >= 7): " + countPass);
    }
}