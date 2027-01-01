namespace UMS.Dtos.Reponses;

public record EnrollmentResponse
{
    public int StudentId { get; init; }
    public int CourseId { get; init; }
}
