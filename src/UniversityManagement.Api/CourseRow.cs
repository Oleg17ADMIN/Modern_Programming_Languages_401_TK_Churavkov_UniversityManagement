namespace UniversityManagement.Api;

public class CourseRow
{
    public Guid Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";

    public List<EnrollmentRow> Enrollments { get; set; } = new();
}
