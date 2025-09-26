var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/messageboard", (mSGB))
app.MapPost("/comment", () => "");

app.Run();
