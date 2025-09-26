using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/health", () => Results.Ok());
app.MapGet("/status", () => Results.Json(new{ ok=true, time=DateTime.UtcNow }));
app.Run("http://0.0.0.0:6100");
