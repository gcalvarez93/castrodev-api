// Path: Program.cs
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Api.Common.Domain.Repositories;
using Api.Common.Infrastructure.Repositories;
using Api.Common.Presentation;
using Api.Modules.Finance.Domain.Repositories;
using Api.Modules.Finance.Infrastructure.Repositories;
using Api.Modules.Finance.Presentation;
using Api.Modules.Finance.Domain.Services;
using Api.Modules.Finance.Infrastructure.Services;
using Api.Modules.Habits.Domain.Repositories;
using Api.Modules.Habits.Infrastructure.Repositories;
using Api.Modules.Habits.Presentation;
using Api.Modules.Tasks.Domain.Repositories;
using Api.Modules.Tasks.Infrastructure.Repositories;
using Api.Modules.Tasks.Presentation;
using Api.Modules.BudgetScanner.Domain.Repositories;
using Api.Modules.BudgetScanner.Infrastructure.Repositories;
using Api.Modules.BudgetScanner.Presentation;
using Api.Modules.RecipeManager.Domain.Repositories;
using Api.Modules.RecipeManager.Infrastructure.Repositories;
using Api.Modules.RecipeManager.Presentation;
using Api.Modules.WorkoutTracker.Domain.Repositories;
using Api.Modules.WorkoutTracker.Infrastructure.Repositories;
using Api.Modules.WorkoutTracker.Presentation;

var builder = WebApplication.CreateBuilder(args);

// Firebase Admin SDK and Firestore need real Google credentials. Integration tests run in the
// "Testing" environment and register their own replacements instead.
if (!builder.Environment.IsEnvironment("Testing"))
{
    // Firebase Admin SDK
    FirebaseApp.Create(new AppOptions
    {
        Credential = GoogleCredential.GetApplicationDefault()
    });

    // Firestore
    builder.Services.AddSingleton(_ =>
        FirestoreDb.Create(builder.Configuration["Firebase:ProjectId"]
            ?? throw new InvalidOperationException("Firebase:ProjectId is not configured.")));
}

// HttpClients
builder.Services.AddHttpClient("TheMealDB", client =>
{
    client.BaseAddress = new Uri("https://www.themealdb.com/api/json/v1/1/");
});
builder.Services.AddHttpClient("Wger", client =>
{
    client.BaseAddress = new Uri("https://wger.de/api/v2/");
});

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<IExcelService, ExcelService>();
builder.Services.AddScoped<IOcrService, OcrService>();
builder.Services.AddScoped<IHabitRepository, HabitRepository>();
builder.Services.AddScoped<IHabitCompletionRepository, HabitCompletionRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IBoardRepository, BoardRepository>();
builder.Services.AddScoped<ILabelRepository, LabelRepository>();
builder.Services.AddScoped<IScannerBudgetRepository, ScannerBudgetRepository>();
builder.Services.AddScoped<IScannerTransactionRepository, ScannerTransactionRepository>();
builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();
builder.Services.AddScoped<IMealPlanRepository, MealPlanRepository>();
builder.Services.AddScoped<IShoppingListRepository, ShoppingListRepository>();
builder.Services.AddScoped<IRoutineRepository, RoutineRepository>();
builder.Services.AddScoped<IWorkoutSessionRepository, WorkoutSessionRepository>();
builder.Services.AddScoped<IBodyWeightRepository, BodyWeightRepository>();

// Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = $"https://securetoken.google.com/{builder.Configuration["Firebase:ProjectId"]}";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = $"https://securetoken.google.com/{builder.Configuration["Firebase:ProjectId"]}",
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Firebase:ProjectId"],
            ValidateLifetime = true
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok("CastroDev API running")).AllowAnonymous();
app.MapUserEndpoints();
app.MapTransactionEndpoints();
app.MapCategoryEndpoints();
app.MapBudgetEndpoints();
app.MapHabitEndpoints();
app.MapTaskEndpoints();
app.MapBudgetScannerEndpoints();
app.MapRecipeEndpoints();
app.MapWorkoutEndpoints();

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Run($"http://0.0.0.0:{port}");

// Makes the entry point visible to WebApplicationFactory in the integration tests.
public partial class Program { }