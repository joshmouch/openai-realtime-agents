using Microsoft.OpenApi.Models;
using OpenAIRealtimeAgents.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "OpenAI Realtime Agents API", 
        Version = "v1",
        Description = "API for OpenAI chat completions and realtime sessions"
    });
});

// Register services
builder.Services.AddScoped<IOpenAIService, OpenAIClientService>();
builder.Services.AddHostedService<FrontendService>();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000") // Next.js default port
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "OpenAI Realtime Agents API v1");
    });
}

app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
