using GameStoreApp.Dtos;

namespace GameStoreApp.Endpoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";
    private static readonly List<GameDto> games = [
    new(
        1,
        "The Legend of Zelda: Breath of the Wild",
        "Action-Adventure",
        59.99m,
        new DateOnly(2017, 3, 3)
        ),

    new(
        2,
        "Red Dead Redemption 2", "Action-Adventure",
        59.99m,
        new DateOnly(2018, 10, 26)
        ),
    new(
        3,
        "The Witcher 3: Wild Hunt",
        "RPG",
        39.99m,
        new DateOnly(2015, 5, 19)
        ),
    new(
        4,
        "Cyberpunk 2077",
        "RPG",
        59.99m,
        new DateOnly(2025,6,20)
        )
    ];

    public static void MapGamesEndpoints(this WebApplication app)
    {   
        var group = app.MapGroup("/games");


        //Get all games
        group.MapGet("/", () => games);


        //Get specific game --games/1
        group.MapGet("/{id}", (int id) =>
        {
            var game = games.Find(game => game.Id == id);

            return game is null ? Results.NotFound() : Results.Ok(game);
        }
        ).WithName(GetGameEndpointName);


        //POST games
        group.MapPost("/", (CreateGameDto newGame) =>
        {
            GameDto game = new(
                games.Count + 1,
                newGame.title,
                newGame.genre,
                newGame.price,
                newGame.date

            );

            games.Add(game);

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
        });

        //PUT games/id
        group.MapPut("/{id}", (int id, UpdateGamesDto newgame) =>
        {
            var index = games.FindIndex(games => games.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            games[index] = new GameDto(
                id,
                newgame.title,
                newgame.genre,
                newgame.price,
                newgame.releaseDate
            );

            return Results.NoContent();
        });

        //DELETE games/1

        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(games => games.Id == id);

            return Results.NoContent();
        });
    }
}
