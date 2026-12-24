

using System;
using System.Collections.Generic;
using System.Linq;

// Student class
public class Student
{
	public int Id { get; set; }
	public string Name { get; set; }
	public string Department { get; set; }
	public int Age { get; set; }
	public double GPA { get; set; }
}

// Student Service class
public class StudentService
{
	public List<Student> GetStudents()
	{
		return new List<Student>
		{
			new Student { Id = 1, Name = "Aarav", Department = "CS", Age = 20, GPA = 8.9 },
			new Student { Id = 2, Name = "Priya", Department = "CS", Age = 21, GPA = 9.4 },
			new Student { Id = 3, Name = "Rohan", Department = "ECE", Age = 22, GPA = 7.2 },
			new Student { Id = 4, Name = "Ananya", Department = "MECH", Age = 20, GPA = 8.1 },
			new Student { Id = 5, Name = "Vikram", Department = "CS", Age = 23, GPA = 6.5 },
			new Student { Id = 6, Name = "Neha", Department = "ECE", Age = 21, GPA = 8.9 },
			new Student { Id = 7, Name = "Kabir", Department = "MECH", Age = 22, GPA = 7.8 }
		};
	}

	// Filter CS students
	public List<Student> FilterData()
	{
		var students = GetStudents();

		var csStudents = students
			.Where(s => s.Department == "CS" && s.GPA > 8.5)
			.ToList();

		return csStudents;
	}
}

// Main Program class
public class Program
{
	public static void Main(string[] args)
	{
		StudentService service = new StudentService();

		List<Student> students = service.FilterData();

		Console.WriteLine("CS Department Students:");
		Console.WriteLine("-----------------------");

		foreach (var student in students)
		{
			Console.WriteLine($"ID: {student.Id}");
			Console.WriteLine($"Name: {student.Name}");
			Console.WriteLine($"Department: {student.Department}");
			Console.WriteLine($"Age: {student.Age}");
			Console.WriteLine($"GPA: {student.GPA}");
			Console.WriteLine("-----------------------");
		}
	}
}


