using UniversityManagement.Domain;

namespace UniversityManagement.Api;

public record EnrollmentEntry(Course Course, Enrollment Enrollment);

public class UniversityStore
{
    private readonly object _lock = new();
    private readonly List<Student> _students = new();
    private readonly List<Course> _courses = new();

    public UniversityStore()
    {
        var students = new InMemoryRepository<Student>();
        var courses = new InMemoryRepository<Course>();
        TestDataSeeder.Seed(students, courses);

        _students.AddRange(students.GetAll());
        _courses.AddRange(courses.GetAll());
    }

    public List<EnrollmentEntry> GetEnrollments()
    {
        lock (_lock)
        {
            var result = new List<EnrollmentEntry>();
            foreach (var course in _courses)
            {
                foreach (var enrollment in course.Enrollments)
                {
                    result.Add(new EnrollmentEntry(course, enrollment));
                }
            }
            return result;
        }
    }

    public EnrollmentEntry? FindEnrollment(Guid id)
    {
        foreach (var entry in GetEnrollments())
        {
            if (entry.Enrollment.Id == id)
                return entry;
        }
        return null;
    }

    public Course? FindCourse(string? code)
    {
        lock (_lock)
        {
            foreach (var course in _courses)
            {
                string courseCode = $"{course.Code.Department}-{course.Code.Number}";
                if (string.Equals(courseCode, code, StringComparison.OrdinalIgnoreCase))
                    return course;
            }
            return null;
        }
    }

    public EnrollmentEntry Enroll(string studentName, string studentEmail, Course course)
    {
        lock (_lock)
        {
            Student? student = null;
            foreach (var existing in _students)
            {
                if (existing.Email == studentEmail)
                    student = existing;
            }

            if (student == null)
            {
                student = new Student { Name = studentName, Email = studentEmail };
                _students.Add(student);
            }

            course.EnrollStudent(student);
            var enrollment = course.Enrollments.Last();
            return new EnrollmentEntry(course, enrollment);
        }
    }
}
