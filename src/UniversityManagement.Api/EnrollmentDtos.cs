namespace UniversityManagement.Api;

public record CreateEnrollmentRequest(string StudentName, string StudentEmail, string CourseCode);

public record GradeRequest(double Score);

public record ErrorResponse(string Error);

public record EnrollmentResponse(Guid Id, string StudentName, string CourseCode, string CourseName, string Status, double? Grade)
{
    public static EnrollmentResponse From(EnrollmentEntry entry)
    {
        var enrollment = entry.Enrollment;
        var course = entry.Course;

        double? grade = null;
        if (enrollment.HasGrade)
            grade = enrollment.Grade;

        return new EnrollmentResponse(
            enrollment.Id,
            enrollment.Student.Name,
            $"{course.Code.Department}-{course.Code.Number}",
            course.Name,
            enrollment.Status.ToString(),
            grade);
    }
}
