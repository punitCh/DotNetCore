using System.ComponentModel.DataAnnotations;

namespace GameStoreApp.Dtos;

public record CreateGameDto
(
    [Required][StringLength(50)]string title,
    [Required][StringLength(50)]string genre,
    [Range(1,100)]decimal price,
    DateOnly date
);
