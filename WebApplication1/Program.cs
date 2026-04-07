using WebApplication1.Dtos;

var builder = WebApplication.CreateBuilder(args);

// The builder is used for configuration, environment, logging, and dependency injection and services. It is used to set up the application before it is built and run.


List<GameDtos> games = [

    new GameDtos(1, "The Legend of Zelda: Breath of the Wild", "Action-adventure", 59.99m, new DateTime(2017, 3, 3)),
    new GameDtos(2, "Super Mario Odyssey", "Platformer", 59.99m, new DateTime(2017, 10, 27)),
    new GameDtos(3, "Red Dead Redemption 2", "Action-adventure", 59.99m, new DateTime(2018, 10, 26)),
    new GameDtos(4, "The Witcher 3: Wild Hunt", "Action RPG", 39.99m, new DateTime(2015, 5, 19)),
    new GameDtos(5, "Minecraft", "Sandbox", 26.95m, new DateTime(2011, 11, 18))

];

var app = builder.Build();

// get all games
app.MapGet("/games", () => games);

// get game by id
app.MapGet("/games/{id}", (int id) =>
{
    var game = games.FirstOrDefault(g => g.Id == id);
    return game is not null ? Results.Ok(game) : Results.NotFound();
});

// create a new game
app.MapPost("/games", (CreateGameDto newGame) =>
{
    var game = new GameDtos(games.Count + 1, newGame.Name, newGame.Genre, newGame.Price, newGame.ReleaseDate);
    games.Add(game);
    return Results.Created($"/games/{game.Id}", game);
});

app.Run();
