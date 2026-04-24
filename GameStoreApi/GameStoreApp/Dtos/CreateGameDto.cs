namespace GameStoreApp.Dtos;

public record CreateGameDto
(
    string title,
    string genre,
    decimal price,
    DateOnly date
);
