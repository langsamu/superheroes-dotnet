var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHybridCache();
builder.Services.AddHttpClient<ICharactersProvider, CharactersProvider>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.MapControllers();

app.Run();
