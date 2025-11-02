using Microsoft.EntityFrameworkCore;
using MiniBlogAPI;
using MiniBlogAPI.Controllers;
using MiniBlogAPI.Models;
using HotChocolate.AspNetCore;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services
    .AddPooledDbContextFactory<ApplicationDbContext>(
        options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Queries>()
    .AddMutationType<Mutations>()
    .AddSubscriptionType<Subscriptions>()
    .AddInMemorySubscriptions()
    .RegisterDbContextFactory<ApplicationDbContext>();

//.AddQueryType<Queries>()




var app = builder.Build();

// Configure the HTTP request pipeline.


app.UseHttpsRedirection();

app.UseAuthorization();
app.MapGraphQL("/graphql");

app.MapControllers();

app.Run();
