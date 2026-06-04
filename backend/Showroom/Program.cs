using Showroom.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddShowroomApi(builder.Configuration);

var app = builder.Build();

app.UseShowroomApi();

app.Run();
