using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Anh", Age = 16 },
            new Student { Id = 2, Name = "Duy", Age = 17 },
            new Student { Id = 3, Name = "An", Age = 15 },
            new Student { Id = 4, Name = "Dong", Age = 18 },
            new Student { Id = 5, Name = "Teo", Age = 19 }
        };

        Console.WriteLine("\n Danh sach toan bo hoc sinh:");
        students.ForEach(s => Console.WriteLine($"ID: {s.Id}, Ten: {s.Name}, Tuoi: {s.Age}"));


        Console.WriteLine("\n Hoc sinh co tuoi tu 15 den 18:");
        var ageRange = students.Where(s => s.Age >= 15 && s.Age <= 18);
        foreach (var s in ageRange)
            Console.WriteLine($"Ten: {s.Name}, Tuoi: {s.Age}");


        Console.WriteLine("\n Hoc sinh co ten bat dau bang chu 'A':");
        var nameStartsWithA = students.Where(s => s.Name.StartsWith("A"));
        foreach (var s in nameStartsWithA)
            Console.WriteLine($"Ten: {s.Name}, Tuoi: {s.Age}");


        Console.WriteLine("\n Tong tuoi cua tat ca hoc sinh:");
        var totalAge = students.Sum(s => s.Age);
        Console.WriteLine($"Tong tuoi: {totalAge}");


        Console.WriteLine("\n Hoc sinh co tuoi lon nhat:");
        var maxAge = students.Max(s => s.Age);
        var oldestStudent = students.First(s => s.Age == maxAge);
        Console.WriteLine($"Ten: {oldestStudent.Name}, Tuoi: {oldestStudent.Age}");


        Console.WriteLine("\n Danh sach hoc sinh sap xep theo tuoi tang dan:");
        var sortedByAge = students.OrderBy(s => s.Age);
        foreach (var s in sortedByAge)
            Console.WriteLine($"Ten: {s.Name}, Tuoi: {s.Age}");
    }
}