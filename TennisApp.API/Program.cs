using FluentValidation;
using MediatR;
using System.IdentityModel.Tokens.Jwt;
using TennisApp.Application.Contracts.Repositories;
using TennisApp.Application.Contracts.Services;
using TennisApp.Application.Handlers.Tournaments;
using TennisApp.Application.Services;
using TennisApp.Application.Validators;
using TennisApp.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Get Auth0 settings from environment variables or app settings
var auth0Domain = builder.Configuration["Auth0:Domain"];
var auth0ApiIdentifier = builder.Configuration["Auth0:CallbackUrl"];


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi();

builder.Services.AddMediatR(typeof(CreateTournamentCommandHandler).Assembly);


builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
    // Add Auth0 JWT Bearer Authentication to Swagger UI
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

// JWT Authentication setup
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = $"https://{auth0Domain}/"; 
        options.Audience = auth0ApiIdentifier;          
    });


builder.Services.AddAuthorization();

#region Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<IRegistrationRepository, RegistrationRepository>();
builder.Services.AddScoped<ITournamentRepository, TournamentRepository>();
builder.Services.AddScoped<IMatchRepository, MatchRepository>();
builder.Services.AddScoped<IRoundRepository, RoundRepository>();
#endregion

#region Services
builder.Services.AddScoped<IUserPlayerService, UserPlayerService>();
builder.Services.AddScoped<IMatchScheduler, MatchScheduler>();

#endregion


//Fluent Validations
builder.Services.AddValidatorsFromAssemblyContaining<RegisterToTournamentCommandValidator>();


builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
   app.UseSwagger();
   app.UseSwaggerUI();
   app.MapOpenApi();
}
app.UseHttpsRedirection();
app.UseAuthentication();  
app.UseAuthorization();   


app.MapControllers();

app.Run();
