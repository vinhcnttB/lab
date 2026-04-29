var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var students = new List<Student>
{
    new Student(1, "Nguyen Van An", "Information Technology", 2, "an.nguyen@example.com"),
    new Student(2, "Tran Thi Binh", "Software Engineering", 3, "binh.tran@example.com"),
    new Student(3, "Le Minh Chau", "Computer Science", 1, "chau.le@example.com"),
    new Student(4, "Pham Quoc Dung", "Data Science", 4, "dung.pham@example.com"),
    new Student(5, "Hoang Thu Ha", "Cyber Security", 2, "ha.hoang@example.com")
};

app.MapGet("/", () => new
{
    Project = "Student Management API",
    Subject = "Introduction to DevOps",
    Assignment = "Assignment 03: Docker Image and Container",
    Description = "A simple ASP.NET Core Web API for managing student information.",
    Endpoints = new[]
    {
        "GET /",
        "GET /students",
        "GET /students/{id}",
        "GET /health"
    }
});

app.MapGet("/students", () => students);

app.MapGet("/students/{id:int}", (int id) =>
{
    var student = students.FirstOrDefault(s => s.Id == id);

    if (student is null)
    {
        return Results.NotFound(new
        {
            Message = $"Student with ID {id} was not found."
        });
    }

    return Results.Ok(student);
});

app.MapGet("/health", () => new
{
    Status = "Healthy",
    Service = "Student Management API",
    Environment = "Docker Container Ready"
});

app.Run();

record Student(
    int Id,
    string FullName,
    string Major,
    int Year,
    string Email
);
