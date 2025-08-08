using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Application.Queries.GetUser;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Repositories.Dynamodb;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMediatR(typeof(GetUserQuery));

//Repositories
builder.Services.AddScoped<IRepository<User>, UserRepository>();

builder.Services.AddAWSService<IAmazonDynamoDB>();
builder.Services.AddScoped<IDynamoDBContext, DynamoDBContext>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
