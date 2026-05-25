using API.Exceptions.Handlers;
using API.Models.Commands;
using API.Services.Auth;
using API.Services.Background;
using API.Services.Connection;
using API.Services.Database;
using API.Services.Files;
using API.Services.Handlers;
using Microsoft.OpenApi;
using Minio;
using Minio.AspNetCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddExceptionHandler<CustomExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddHostedService<GenderInitializeService>();
builder.Services.AddTransient<IConnectionService<NpgsqlConnection>, NpgsqlConnectionService>();
builder.Services.AddTransient<IGenderRepository, GenderRepository>();
builder.Services.AddTransient<IGenderService,GenderService>();
builder.Services.AddTransient<ICommandFactory<CreateGenderCommand>, CreateGenderCommandFactory>();
builder.Services.AddTransient<ICommandFactory<CreateSpeciesCommand>, CreateSpeciesCommandFactory>();
builder.Services.AddTransient<ISpeciesService, SpeciesService>();
builder.Services.AddTransient<ISpeciesRepository,SpeciesRepository>();
builder.Services.AddTransient<IPetRepository,PetRepository>();
builder.Services.AddTransient<IPetHandler,PetHandler>();
builder.Services.AddScoped<AccessTokenSettings>();
builder.Services.AddScoped<MinioSettings>();
builder.Services.AddTransient<IFileRepository,FileRepository>();
builder.Services.AddTransient<IFileHandler, FileHandler>();
builder.Services.AddTransient<IAccessTokenGenerator, AccessTokenGenerator>();
builder.Services.AddTransient<IRefreshTokenGenerator, RefreshTokenGenerator>();
builder.Services.AddTransient<IAuthHandler, AuthHandler>();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddTransient<RefreshTokenSettings>();
builder.Services.AddMediatR(c =>
{
    c.RegisterServicesFromAssemblies(typeof(Program).Assembly);
});
builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    var settings = new AccessTokenSettings(builder.Configuration);
    options.TokenValidationParameters = new()
    {
        ValidateAudience = true,
        ValidateIssuer = true,
        ValidateLifetime = true,
        ValidateSignatureLast = true,
        ValidIssuer = settings.Issuer,
        ValidAudience = settings.Audience,
        IssuerSigningKey = settings.GetSymmetricSecurityKey()
    };
});

builder.Services.AddMinio(options =>
{
    var settings = new MinioSettings(builder.Configuration);
    options.WithCredentials(settings.AccessKey,settings.SecretKey);
    options.WithEndpoint(settings.Endpoint);
    options.WithSSL(settings.UseSSL);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
