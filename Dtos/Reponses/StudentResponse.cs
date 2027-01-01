namespace UMS.Dtos.Reponses;

public record StudentResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public int DepartmentId { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
