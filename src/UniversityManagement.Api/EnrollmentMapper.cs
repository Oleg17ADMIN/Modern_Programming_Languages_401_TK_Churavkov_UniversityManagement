using UniversityManagement.Domain;

namespace UniversityManagement.Api;

public static class EnrollmentMapper
{
    public static Enrollment ToDomain(EnrollmentRow row)
    {
        var student = new Student { Name = row.StudentName, Email = row.StudentEmail };
        var enrollment = new Enrollment(student);

        if (row.FinalGrade != null)
            enrollment.AssignGrade(row.FinalGrade.Value);

        if (row.Status == EnrollmentStatus.Completed || row.Status == EnrollmentStatus.Failed)
            enrollment.Complete();

        if (row.Status == EnrollmentStatus.Cancelled)
            enrollment.Cancel();

        return enrollment;
    }
}
