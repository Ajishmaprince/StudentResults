using System;
using StudentResults.Core;

Repository<Student> repository = new Repository<Student>();
ResultService service = new ResultService();

repository.ItemAdded += student =>
{
    Console.WriteLine(student.Name + " added successfully");
};

repository.Add(new Student(101, "Ajishma", 95));
repository.Add(new Student(102, "Priya", 85));
repository.Add(new Student(103, "Divya", 75));
repository.Add(new Student(104, "Anu", 40));

Console.WriteLine("\nSTUDENT RESULT REPORT");
Console.WriteLine("-------------------------");

foreach (Student student in repository.GetAll())
{
    Console.WriteLine(
        $"{student.Id} {student.Name} " +
        $"{student.Marks} {service.CalculateGrade(student.Marks)}"
    );
}