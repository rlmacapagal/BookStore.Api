using Microsoft.EntityFrameworkCore;
using BookStore.Api.Brokers.Storages;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BookStore.Api.Services.Foundations.Books;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<StorageBroker>(options => options.UseInMemoryDatabase("BookStoreDb")); // This line registers the StorageBroker as a service in the dependency injection container and configures it to use an in-memory database named "BookStoreDb". This allows the application to perform data operations using Entity Framework Core without needing a physical database, which is useful for development and testing purposes. The in-memory database will be created and managed by Entity Framework Core, and it will exist only for the duration of the application's runtime.

builder.Services.AddScoped<IStorageBroker, StorageBroker>(); // This line registers the StorageBroker as a scoped service in the dependency injection container, meaning that a new instance of StorageBroker will be created for each HTTP request. The IStorageBroker interface is used to define the contract for storage operations, and by registering it with the implementation of StorageBroker, we can inject the IStorageBroker into other parts of the application (e.g., controllers, services) to perform data operations without directly depending on the concrete implementation. This promotes loose coupling and makes it easier to manage dependencies within the application.

builder.Services.AddScoped<IBookService, BookService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
