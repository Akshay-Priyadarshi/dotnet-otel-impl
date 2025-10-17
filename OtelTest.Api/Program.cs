using OtelTest.Api.Setups;

var builder = WebApplication.CreateBuilder(args);
builder.Setup();
var app = builder.Build();
app.Setup();
app.Logger.LogInformation("Starting OtelTest.Api application");
app.Run();
