using UniversityManagement.Domain;

namespace UniversityManagement.Api;

public class EnrollmentRow
{
    public Guid Id { get; set; }

    public Guid CourseId { get; set; }
    public CourseRow? Course { get; set; }

    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public string StudentEmail { get; set; } = "";

    public EnrollmentStatus Status { get; set; }
    public double? FinalGrade { get; set; }
}
