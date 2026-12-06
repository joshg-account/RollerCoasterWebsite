using Microsoft.VisualBasic;
using SpellChecker;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton(new SpellCheckerService(AppContext.BaseDirectory));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("AllowAll");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/spellcheck/{checking}", (string checking, SpellCheckerService spellChecker) =>
{
    string[] info = spellChecker.SpellCheck(checking).ToArray();
    if (info.Length == 1)
    {
            return new Spellings(true, new string[]{info[0]}, info[0], "park", "Open", "1/1/2027", "manufacturer", "2.17km", "513ft", "75km/h", "3", new string[] {"Thorpe Park", "Alton Towers"}, "18 people", "2 carts, 3 rows, 3 seats per row", new string[] {"Big", "Cool", "Fun"});
    }
    else return new Spellings(false, info, "false", "false", "false", "false", "false", "false", "false", "false", "false", new string[] {}, "false", "false",new string[]{"false"});
})
.WithName("GetSpellCheck");

app.Run();

record Spellings(bool link, string[] names, string name, string park, string status, string opened, string manufacturer, string leng, string height, string speed, string inversions, string[] relocations, string capacity, string arrangement, string[] elements);