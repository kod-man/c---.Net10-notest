namespace WebApplication1.Dtos;

public record  CreateGameDto(
    string Name,
    string Genre,
    decimal Price,
    DateTime ReleaseDate
);
