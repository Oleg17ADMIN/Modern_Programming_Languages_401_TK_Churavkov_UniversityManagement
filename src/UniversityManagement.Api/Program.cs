using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api;
using UniversityManagement.Domain;
using UniversityManagement.Domain.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<UniversityDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddSingleton<IStudentNotifier, ConsoleStudentNotifier>();
builder.Services.AddTransient<EnrollmentApplicationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapGet("/enrollments", async (string? status, UniversityDbContext db, CancellationToken cancellationToken) =>
{
    EnrollmentStatus? filter = null;
    if (status != null)
    {
        if (!Enum.TryParse<EnrollmentStatus>(status, true, out var parsed) || !Enum.IsDefined(parsed))
            return Results.BadRequest(new ErrorResponse("Невідомий статус. Допустимі: Active, Completed, Failed, Cancelled."));

        filter = parsed;
    }

    IQueryable<EnrollmentRow> query = db.Enrollments.AsNoTracking().Include(e => e.Course);
    if (filter != null)
    {
        var wanted = filter.Value;
        query = query.Where(e => e.Status == wanted);
    }

    var rows = await query.ToListAsync(cancellationToken);

    var list = new List<EnrollmentResponse>();
    foreach (var row in rows)
    {
        list.Add(EnrollmentResponse.From(row));
    }
    return Results.Ok(list);
});

app.MapGet("/enrollments/{id:guid}", async (Guid id, UniversityDbContext db, CancellationToken cancellationToken) =>
{
    var row = await db.Enrollments
        .Include(e => e.Course)
        .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    if (row == null)
        return Results.NotFound(new ErrorResponse("Зарахування не знайдено."));

    return Results.Ok(EnrollmentResponse.From(row));
});

app.MapPost("/enrollments", async (CreateEnrollmentRequest request, UniversityDbContext db, CancellationToken cancellationToken) =>
{
    var code = (request.CourseCode ?? "").Trim().ToUpper();
    var course = await db.Courses.FirstOrDefaultAsync(c => c.Code == code, cancellationToken);
    if (course == null)
        return Results.NotFound(new ErrorResponse("Курс не знайдено."));

    Student student;
    try
    {
        student = new Student { Name = request.StudentName, Email = request.StudentEmail };
    }
    catch (ArgumentException)
    {
        return Results.BadRequest(new ErrorResponse("Потрібні коректні ім'я та email студента."));
    }

    var existing = await db.Enrollments.FirstOrDefaultAsync(e => e.StudentEmail == student.Email, cancellationToken);
    var studentId = existing != null ? existing.StudentId : student.Id;

    var alreadyEnrolled = await db.Enrollments.AnyAsync(e => e.CourseId == course.Id && e.StudentId == studentId, cancellationToken);
    if (alreadyEnrolled)
        return Results.Conflict(new ErrorResponse($"Студента {student.Name} уже записано на курс «{course.Name}»: повторне зарахування заборонене."));

    var row = new EnrollmentRow
    {
        Id = Guid.NewGuid(),
        CourseId = course.Id,
        Course = course,
        StudentId = studentId,
        StudentName = student.Name,
        StudentEmail = student.Email,
        Status = EnrollmentStatus.Active,
        FinalGrade = null
    };

    db.Enrollments.Add(row);
    await db.SaveChangesAsync(cancellationToken);

    return Results.Created($"/enrollments/{row.Id}", EnrollmentResponse.From(row));
});

app.MapPost("/enrollments/{id:guid}/grade", async (Guid id, GradeRequest request, UniversityDbContext db, EnrollmentApplicationService service, CancellationToken cancellationToken) =>
{
    var row = await db.Enrollments
        .Include(e => e.Course)
        .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    if (row == null)
        return Results.NotFound(new ErrorResponse("Зарахування не знайдено."));

    var enrollment = EnrollmentMapper.ToDomain(row);

    try
    {
        service.AssignGrade(enrollment, request.Score);
    }
    catch (ArgumentOutOfRangeException)
    {
        return Results.BadRequest(new ErrorResponse("Оцінка має бути від 0 до 100."));
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new ErrorResponse(ex.Message));
    }

    row.FinalGrade = enrollment.Grade;
    await db.SaveChangesAsync(cancellationToken);

    return Results.Ok(EnrollmentResponse.From(row));
});

app.Run();
