using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api;
using UniversityManagement.Domain;
using UniversityManagement.Domain.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<UniversityDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddSingleton<UniversityStore>();
builder.Services.AddSingleton<IStudentNotifier, ConsoleStudentNotifier>();
builder.Services.AddTransient<EnrollmentApplicationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapGet("/enrollments", (string? status, UniversityStore store) =>
{
    EnrollmentStatus? filter = null;
    if (status != null)
    {
        if (!Enum.TryParse<EnrollmentStatus>(status, true, out var parsed) || !Enum.IsDefined(parsed))
            return Results.BadRequest(new ErrorResponse("Невідомий статус. Допустимі: Active, Completed, Failed, Cancelled."));

        filter = parsed;
    }

    var list = new List<EnrollmentResponse>();
    foreach (var entry in store.GetEnrollments())
    {
        if (filter == null || entry.Enrollment.Status == filter)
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

    try
    {
        var entry = store.Enroll(request.StudentName, request.StudentEmail, course);
        return Results.Created($"/enrollments/{entry.Enrollment.Id}", EnrollmentResponse.From(entry));
    }
    catch (ArgumentException)
    {
        return Results.BadRequest(new ErrorResponse("Потрібні коректні ім'я та email студента."));
    }
    catch (DomainRuleViolationException ex)
    {
        return Results.Conflict(new ErrorResponse(ex.Message));
    }
});

app.MapPost("/enrollments/{id:guid}/grade", (Guid id, GradeRequest request, UniversityStore store, EnrollmentApplicationService service) =>
{
    var entry = store.FindEnrollment(id);
    if (entry == null)
        return Results.NotFound(new ErrorResponse("Зарахування не знайдено."));

    try
    {
        service.AssignGrade(entry.Enrollment, request.Score);
        return Results.Ok(EnrollmentResponse.From(entry));
    }
    catch (ArgumentOutOfRangeException)
    {
        return Results.BadRequest(new ErrorResponse("Оцінка має бути від 0 до 100."));
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new ErrorResponse(ex.Message));
    }
});

app.Run();
