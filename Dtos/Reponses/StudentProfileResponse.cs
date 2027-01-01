namespace UMS.Dtos.Reponses;

public record StudentProfileResponse
{
    public int Id { get; init; }
    public int StudentId { get; init; }
    public string? Address { get; init; }
    public string? Phone { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
