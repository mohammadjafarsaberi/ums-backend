namespace UMS.Dtos.Reponses;

public record DepartmentResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
