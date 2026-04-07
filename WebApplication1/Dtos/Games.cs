namespace WebApplication1.Dtos;

public record GameDtos (
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateTime ReleaseDate
);
