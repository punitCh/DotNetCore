using GameStoreApp.Dtos;


const string GetGameEndpointName = "GetGame";
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
List<CreateGameDto>newGames =[];

List<GameDto> games = [
    new
    (1,
     "The Legend of Zelda: Breath of the Wild",
     "Action-Adventure",
     59.99m,
     new DateOnly(2017, 3, 3)),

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
    
//Get all games
app.MapGet("/games", () => games);


//Get specific game --games/1
app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id==id)).WithName(GetGameEndpointName);

//POST games
app.MapPost("/games", (CreateGameDto newGame) =>
{
    GameDto game =new(
        games.Count + 1,
        newGame.title,
        newGame.genre,
        newGame.price,
        newGame.date

    );

    games.Add(game);

    return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
});

app.Run();
