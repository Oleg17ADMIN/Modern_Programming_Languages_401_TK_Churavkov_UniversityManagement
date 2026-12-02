namespace UniversityManagement.Api;

public record CreateEnrollmentRequest(string StudentName, string StudentEmail, string CourseCode);

public record GradeRequest(double Score);

public record ErrorResponse(string Error);

public record EnrollmentResponse(Guid Id, string StudentName, string CourseCode, string CourseName, string Status, double? Grade)
{
    public static EnrollmentResponse From(EnrollmentRow row)
    {
        string courseCode = "";
        string courseName = "";
        if (row.Course != null)
        {
            courseCode = row.Course.Code;
            courseName = row.Course.Name;
        }

        return new EnrollmentResponse(
            row.Id,
            row.StudentName,
            courseCode,
            courseName,
            row.Status.ToString(),
            row.FinalGrade);
    }
}
