using Kanban.API.Data;
using Kanban.API.Models;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Kanban.API.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<ApplicationContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions =>
        {
            npgsqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5, // Максимальное количество повторных попыток
                maxRetryDelay: TimeSpan.FromSeconds(30), // Максимальное время ожидания между попытками
                errorCodesToAdd: null // null — используются стандартные ошибки для повтора
            );
        });
});


builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("RedisFactory");
    var redisHost = builder.Configuration["Redis:Connection"] ?? "redis:6379";

    var options = ConfigurationOptions.Parse(redisHost);
    options.AbortOnConnectFail = false;
    options.ConnectRetry = 5;
    options.ConnectTimeout = 5000;
    options.SyncTimeout = 5000;

    logger.LogWarning("Connecting to Redis at {redisHost}", redisHost);

    return ConnectionMultiplexer.Connect(options);
});

builder.Services.AddSingleton<RedisCacheService>();

builder.Services.AddOpenApi();
builder.Services.AddControllers();

var app = builder.Build();






//=======================================================================================

using (var scope = app.Services.CreateScope())
        {
            try
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

                db.Database.EnsureCreated();

            if (!db.Boards.Any())
            {
                    var board1 = new Board
                    {
                        Title = "Project Alpha",
                        Description = "Test board for Project Alpha"
                    };

                    var board2 = new Board
                    {
                        Title = "Project Beta",
                        Description = "Test board for Project Beta"
                    };

                    db.Boards.AddRange(board1, board2);
                    db.SaveChanges();

                    var list1 = new BoardList
                    {
                        BoardId = board1.Id,
                        Title = "To Do",
                        Position = 1
                    };
                    var list2 = new BoardList
                    {
                        BoardId = board1.Id,
                        Title = "In Progress",
                        Position = 2
                    };
                    var list3 = new BoardList
                    {
                        BoardId = board2.Id,
                        Title = "Backlog",
                        Position = 1
                    };

                    db.Lists.AddRange(list1, list2, list3);
                    db.SaveChanges();

                    // Добавляем карточки к спискам
                    var card1 = new Card
                    {
                        ListId = list1.Id,
                        Title = "Setup project structure",
                        Description = "Create initial folders, projects and Dockerfile",
                        Status = "New",
                        Position = 1,
                        UpdatedAt = DateTime.UtcNow
                    };

                    var card2 = new Card
                    {
                        ListId = list2.Id,
                        Title = "Implement authentication",
                        Description = "JWT login/register endpoints",
                        Status = "In Progress",
                        Position = 1,
                        UpdatedAt = DateTime.UtcNow
                    };

                    var card3 = new Card
                    {
                        ListId = list3.Id,
                        Title = "Write documentation",
                        Description = "Initial README and API docs",
                        Status = "New",
                        Position = 1,
                        UpdatedAt = DateTime.UtcNow
                    };

                    db.Cards.AddRange(card1, card2, card3);
                    db.SaveChanges();

            // Логируем результат
                logger.LogInformation("Seeded test data: {boards} boards, {lists} lists, {cards} cards",
                db.Boards.Count(), db.Lists.Count(), db.Cards.Count());

        }

        else
                {
                    logger.LogInformation("Database already contains data. Skipping seeding");
                }
            }
            catch (Exception ex)
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "DB init failed");
            }
        }


        //=======================================================================================


        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();

