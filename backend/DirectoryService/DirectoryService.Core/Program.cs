using Microsoft.OpenApi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Directory Service API",
        Version = "v1",
        Contact = new OpenApiContact
        {
            Name = "Mel1o0das", Email = "m4rsik2016@yandex.ru"
        }
    });
});

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/test", () => "Hello World!");

app.Run();