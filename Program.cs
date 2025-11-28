using Microsoft.EntityFrameworkCore;
using PizzaStore.Models; 

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Pizzas") ?? "Data Source=Pizzas.db";

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<PizzaDb>(options =>
{
    options.UseSqlite("Data Source=pizzas.db"); // Configure connection to SQLite database
});

var app = builder.Build();

// GET all pizzas
app.MapGet("/pizzas", async (PizzaDb db) => await db.Pizzas.ToListAsync());

// POST a new pizza
app.MapPost("/pizza", async (PizzaDb db, Pizza pizza) =>
{
    await db.Pizzas.AddAsync(pizza);
    await db.SaveChangesAsync();
    return Results.Created($"/pizza/{pizza.Id}", pizza);
});

// GET a single pizza by ID
app.MapGet("/pizza/{id}", async (PizzaDb db, int id) => 
{
    var pizza = await db.Pizzas.FindAsync(id);
    return pizza is not null ? Results.Ok(pizza) : Results.NotFound();
});

// PUT to update a pizza by ID
app.MapPut("/pizza/{id}", async (PizzaDb db, Pizza updatepizza, int id) =>
{
    var pizza = await db.Pizzas.FindAsync(id);
    if (pizza is null) return Results.NotFound();
    
    pizza.Name = updatepizza.Name;
    pizza.Description = updatepizza.Description;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

// DELETE a pizza by ID
app.MapDelete("/pizza/{id}", async (PizzaDb db, int id) =>
{
    var pizza = await db.Pizzas.FindAsync(id);
    if (pizza is null)
    {
        return Results.NotFound();
    }

    db.Pizzas.Remove(pizza);
    await db.SaveChangesAsync();
    return Results.Ok();
});

// Basic Check Endpoint
app.MapGet("/", () => "Hello World!");

app.Run();