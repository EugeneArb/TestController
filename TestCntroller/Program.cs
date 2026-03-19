using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Refit;
using System.Text;
using TestCntroller.Abstractions.Providers;
using TestCntroller.Providers;
using TestCntroller.Validators;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 1. Налаштування контролерів та FluentValidation
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<ModelInfoValidator>();

// 2. Налаштування JWT Автентифікації
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddAuthorization();

// 3. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 4. Реєстрація Провайдерів
builder.Services.AddSingleton<IUserProvider, MySqlUserProvider>().AddHostedService(x => x.GetRequiredService<IUserProvider>());
builder.Services.AddSingleton<IMySqlDbConnection, MySqlDbConnectionProvider>(sp => new MySqlDbConnectionProvider(connectionString!));
builder.Services.AddSingleton<IModelProvider, MySqlModelProvider>();
builder.Services.AddSingleton<MySqlDbConnectionProvider>(sp => new MySqlDbConnectionProvider(connectionString!));
builder.Services
    .AddRefitClient<ITVMazeApi>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.tvmaze.com"));

builder.Services.AddScoped<ITvMazeProvider, TvMazeProvider>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();