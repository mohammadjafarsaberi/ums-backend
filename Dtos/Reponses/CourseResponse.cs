namespace UMS.Dtos.Reponses;

public record CourseResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = "";
    public int DepartmentId { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
