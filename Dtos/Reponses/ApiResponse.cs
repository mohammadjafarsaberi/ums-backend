namespace UMS.Dtos.Reponses;

public record ApiResponse<T>(IEnumerable<T> Data);
