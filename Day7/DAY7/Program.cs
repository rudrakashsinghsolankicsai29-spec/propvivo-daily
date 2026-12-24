
using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
	public int Id { get; set; }
	public string Name { get; set; }
	public string Department { get; set; }
	public int Age { get; set; }
	public double GPA { get; set; }
}

public class Enrollment
{
	public int StudentId { get; set; }
	public string CourseName { get; set; }
}

public class StudentCourse
{
	public string StudentName { get; set; }
	public string CourseName { get; set; }

	public StudentCourse(string studentName, string courseName)
	{
		StudentName = studentName;
		CourseName = courseName;
	}
}

public class StudentGroupingData
{
	public string Department { get; set; }
	public int TotalStudents { get; set; }
	public decimal AverageGPA { get; set; }

	public StudentGroupingData(string department, int totalStudents, decimal averageGPA)
	{
		Department = department;
		TotalStudents = totalStudents;
		AverageGPA = averageGPA;
	}
}

// Student Service class
public class StudentService
{
	// Get student records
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

	// Enrollment records
	public List<Enrollment> GetEnrollments()
	{
		return new List<Enrollment>
		{
			new Enrollment { StudentId = 1, CourseName = "C#" },
			new Enrollment { StudentId = 1, CourseName = "SQL" },
			new Enrollment { StudentId = 2, CourseName = "Java" },
			new Enrollment { StudentId = 3, CourseName = "Python" },
			new Enrollment { StudentId = 4, CourseName = "C#" },
			new Enrollment { StudentId = 5, CourseName = "SQL" },
			new Enrollment { StudentId = 6, CourseName = "Java" }
		};
	}

	// Query 1: Filtering and Pagination
	/*
    public List<Student> FilterData(int pageNumber, int pageSize)
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS" && s.GPA > 8.5)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }
    */

	// Query 2: Safe Single Retrieval
	/*
    public Student SafeSingleTimeRetrival()
    {
        return GetStudents().FirstOrDefault(
            s => s.Department == "CIVIL"
        );
    }
    */

	// Query 10: Any() and All()
	/*
    public (bool hasLowGpa, bool isAllAreAdults) CheckingCondition()
    {
        var students = GetStudents();

        bool hasLowGpa = students.Any(s => s.GPA < 7.0);
        bool isAllAreAdults = students.All(s => s.Age >= 18);

        return (hasLowGpa, isAllAreAdults);
    }
    */

	// Query 11: Basic Aggregations
	/*
    public (int totalCsStudents, double averageGpa, double highestGpa)
        BasicAggrigations()
    {
        var students = GetStudents();

        int csCount = students.Count(s => s.Department == "CS");
        double avgGpa = students.Average(s => s.GPA);
        double highestGpa = students.Max(s => s.GPA);

        return (csCount, avgGpa, highestGpa);
    }
    */

	// Query 12: Remove Duplicates
	/*
    public List<string> RemoveDuplicates()
    {
        var students = GetStudents();

        return students
            .Select(s => s.Department)
            .Distinct()
            .ToList();
    }
    */

	// Query 13: Grouping Data
	/*
    public List<StudentGroupingData> GroupingData()
    {
        var students = GetStudents();

        return students
            .GroupBy(s => s.Department)
            .Select(group => new StudentGroupingData(
                group.Key,
                group.Count(),
                Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
            ))
            .ToList();
    }
    */

	// Query 14: Inner Join
	/*
    public List<StudentCourse> InnerJoin()
    {
        var students = GetStudents();
        var enrollments = GetEnrollments();

        return students.Join(
            enrollments,
            student => student.Id,
            enrollment => enrollment.StudentId,
            (student, enrollment) =>
                new StudentCourse(student.Name, enrollment.CourseName)
        ).ToList();
    }
    */

	// Query 15: Flattening Nested Collections
	public List<string> FlattingNestedCollections()
	{
		var studentSkills = new List<(string Name, List<string> Skills)>
		{
			("Aarav", new List<string> { "C#", "SQL" }),
			("Priya", new List<string> { "Python", "C#", "Docker" })
		};

		return studentSkills
			.SelectMany(s => s.Skills)
			.Distinct()
			.ToList();
	}
}

// Main Program class
public class Program
{
	public static void Main(string[] args)
	{
		StudentService service = new StudentService();

		// Query 1: Filtering and Pagination
		/*
        int pageNumber = 1;
        int pageSize = 2;

        List<Student> students = service.FilterData(pageNumber, pageSize);

        foreach (var student in students)
        {
            Console.WriteLine("ID: " + student.Id);
            Console.WriteLine("Name: " + student.Name);
            Console.WriteLine("Department: " + student.Department);
            Console.WriteLine("Age: " + student.Age);
            Console.WriteLine("GPA: " + student.GPA);
        }
        */

		// Query 2: Safe Single Retrieval
		/*
        Student result = service.SafeSingleTimeRetrival();

        if (result != null)
        {
            Console.WriteLine("Student Found: " + result.Name);
        }
        else
        {
            Console.WriteLine("No CIVIL student found.");
        }
        */

		// Query 10: Any() and All()
		/*
        var conditionResult = service.CheckingCondition();

        Console.WriteLine("Has Low GPA: " + conditionResult.hasLowGpa);
        Console.WriteLine("All Are Adults: " + conditionResult.isAllAreAdults);
        */

		// Query 11: Basic Aggregations
		/*
        var aggregationResult = service.BasicAggrigations();

        Console.WriteLine("Total CS Students: " + aggregationResult.totalCsStudents);
        Console.WriteLine("Average GPA: " + aggregationResult.averageGpa);
        Console.WriteLine("Highest GPA: " + aggregationResult.highestGpa);
        */

		// Query 12: Remove Duplicates
		/*
        List<string> departments = service.RemoveDuplicates();

        foreach (var department in departments)
        {
            Console.WriteLine(department);
        }
        */

		// Query 13: Grouping Data
		/*
        List<StudentGroupingData> groupingResult = service.GroupingData();

        foreach (var group in groupingResult)
        {
            Console.WriteLine("Department: " + group.Department);
            Console.WriteLine("Total Students: " + group.TotalStudents);
            Console.WriteLine("Average GPA: " + group.AverageGPA);
        }
        */

		// Query 14: Inner Join
		/*
        List<StudentCourse> joinResult = service.InnerJoin();

        foreach (var item in joinResult)
        {
            Console.WriteLine("Student Name: " + item.StudentName);
            Console.WriteLine("Course Name: " + item.CourseName);
        }
        */

		// Query 15: Flattening Nested Collections
		List<string> skills = service.FlattingNestedCollections();

		Console.WriteLine("Query 15: Flattened Unique Skills");

		foreach (var skill in skills)
		{
			Console.WriteLine(skill);
		}

		Console.ReadLine();
	}
}


