using UniversityManagement.Domain;

namespace UniversityManagement.Api;

public static class UniversitySeed
{
    public static readonly Guid MathId = new("11111111-1111-1111-1111-111111111111");
    public static readonly Guid CsId = new("22222222-2222-2222-2222-222222222222");
    public static readonly Guid DbId = new("33333333-3333-3333-3333-333333333333");
    public static readonly Guid PhysId = new("44444444-4444-4444-4444-444444444444");

    public static CourseRow[] GetCourses()
    {
        return new[]
        {
            new CourseRow { Id = MathId, Code = "MATH-101", Name = "Вища математика" },
            new CourseRow { Id = CsId, Code = "CS-401", Name = "Сучасні мови програмування" },
            new CourseRow { Id = DbId, Code = "DB-301", Name = "Бази даних" },
            new CourseRow { Id = PhysId, Code = "PHYS-201", Name = "Фізика" }
        };
    }

    public static EnrollmentRow[] GetEnrollments()
    {
        return new[]
        {
            Make(1, MathId, "Шевченко Андрій", "shevchenko@example.com", EnrollmentStatus.Active, null),
            Make(2, MathId, "Коваленко Марія", "kovalenko@example.com", EnrollmentStatus.Completed, 92),
            Make(3, MathId, "Бондаренко Олексій", "bondarenko@example.com", EnrollmentStatus.Failed, 55),
            Make(4, CsId, "Ткаченко Софія", "tkachenko@example.com", EnrollmentStatus.Active, null),
            Make(5, CsId, "Мельник Анна", "melnyk@example.com", EnrollmentStatus.Completed, 88),
            Make(6, DbId, "Мороз Назар", "moroz@example.com", EnrollmentStatus.Cancelled, null),
            Make(7, PhysId, "Бойко Ігор", "boyko@example.com", EnrollmentStatus.Completed, 74)
        };
    }

    private static EnrollmentRow Make(int number, Guid courseId, string name, string email, EnrollmentStatus status, double? grade)
    {
        return new EnrollmentRow
        {
            Id = new Guid($"aaaaaaaa-0000-0000-0000-{number:D12}"),
            CourseId = courseId,
            StudentId = new Guid($"bbbbbbbb-0000-0000-0000-{number:D12}"),
            StudentName = name,
            StudentEmail = email,
            Status = status,
            FinalGrade = grade
        };
    }
}
