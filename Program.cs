using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

// Configure Dependency Injection
var services = new ServiceCollection();

services.AddLogging(config =>
{
    config.AddConsole();
    config.SetMinimumLevel(LogLevel.Information);
});

services.AddSingleton<IEnrollmentService, EnrollmentService>();

var serviceProvider = services.BuildServiceProvider();

// Get service
var enrollmentService =
    serviceProvider.GetRequiredService<IEnrollmentService>();

// Create enrollments
var enrollment1 = await enrollmentService.EnrollAsync(
    "STU001",
    "CSharp101");

var enrollment2 = await enrollmentService.EnrollAsync(
    "STU002",
    "DotNet101");

// Display all enrollments
var enrollments = await enrollmentService.GetAllAsync();

Console.WriteLine("\nEnrollments:");
foreach (var e in enrollments)
{
    Console.WriteLine(
        $"ID: {e.Id}, Student: {e.StudentId}, Course: {e.CourseCode}, Date: {e.EnrolledAt}");
}