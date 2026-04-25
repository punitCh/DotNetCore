using System.ComponentModel.DataAnnotations;

namespace GameStoreApp.Dtos;

public record UpdateGamesDto
(
    [Required][StringLength(50)]string title,
    [Required][StringLength(50)]string genre,
    [Range(1,100)]decimal price,
    DateOnly releaseDate

);
