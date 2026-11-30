using UniversityManagement.Api;
using UniversityManagement.Domain.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<UniversityStore>();
builder.Services.AddSingleton<IStudentNotifier, ConsoleStudentNotifier>();
builder.Services.AddTransient<EnrollmentApplicationService>();

var app = builder.Build();

app.MapGet("/enrollments", (UniversityStore store) =>
{
    var list = new List<EnrollmentResponse>();
    foreach (var entry in store.GetEnrollments())
    {
        list.Add(EnrollmentResponse.From(entry));
    }
    return Results.Ok(list);
});

app.MapGet("/enrollments/{id:guid}", (Guid id, UniversityStore store) =>
{
    var entry = store.FindEnrollment(id);
    if (entry == null)
        return Results.NotFound(new ErrorResponse("Зарахування не знайдено."));

    return Results.Ok(EnrollmentResponse.From(entry));
});

app.MapPost("/enrollments", (CreateEnrollmentRequest request, UniversityStore store) =>
{
    var course = store.FindCourse(request.CourseCode);
    if (course == null)
        return Results.NotFound(new ErrorResponse("Курс не знайдено."));

    var entry = store.Enroll(request.StudentName, request.StudentEmail, course);
    return Results.Created($"/enrollments/{entry.Enrollment.Id}", EnrollmentResponse.From(entry));
});

app.MapPost("/enrollments/{id:guid}/grade", (Guid id, GradeRequest request, UniversityStore store, EnrollmentApplicationService service) =>
{
    var entry = store.FindEnrollment(id);
    if (entry == null)
        return Results.NotFound(new ErrorResponse("Зарахування не знайдено."));

    service.AssignGrade(entry.Enrollment, request.Score);
    return Results.Ok(EnrollmentResponse.From(entry));
});

app.Run();
