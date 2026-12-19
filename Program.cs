
using CampusEventRegistration.Data;
using CampusEventRegistration.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)

        // Synchronous seeding
        .UseSeeding((context, _) =>
        {
            var events = new List<Event>
            {
                new Event
                {
                    EventName = "Tech Conference",
                    Description = "A conference about modern technology.",
                    EventDate = new DateTime(2027, 3, 15),
                    Venue = "Main Auditorium",
                    AvailableSeats = 100
                },
                new Event
                {
                    EventName = "Career Fair",
                    Description = "A career fair for university students.",
                    EventDate = new DateTime(2027, 4, 10),
                    Venue = "University Hall",
                    AvailableSeats = 150
                },
                new Event
                {
                    EventName = "Coding Workshop",
                    Description = "A programming workshop.",
                    EventDate = new DateTime(2027, 5, 20),
                    Venue = "Computer Lab",
                    AvailableSeats = 200
                }
            };

            foreach (var eventItem in events)
            {
                bool exists = context.Set<Event>()
                    .Any(e => e.EventName == eventItem.EventName);

                if (!exists)
                {
                    context.Set<Event>().Add(eventItem);
                }
            }

            context.SaveChanges();
        })

        // Asynchronous seeding
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            var events = new List<Event>
            {
                new Event
                {
                    EventName = "Tech Conference",
                    Description = "A conference about modern technology.",
                    EventDate = new DateTime(2027, 3, 15),
                    Venue = "Main Auditorium",
                    AvailableSeats = 100
                },
                new Event
                {
                    EventName = "Career Fair",
                    Description = "A career fair for university students.",
                    EventDate = new DateTime(2027, 4, 10),
                    Venue = "University Hall",
                    AvailableSeats = 150
                },
                new Event
                {
                    EventName = "Coding Workshop",
                    Description = "A programming workshop.",
                    EventDate = new DateTime(2027, 5, 20),
                    Venue = "Computer Lab",
                    AvailableSeats = 200
                }
            };

            foreach (var eventItem in events)
            {
                bool exists = await context.Set<Event>()
                    .AnyAsync(e => e.EventName == eventItem.EventName, cancellationToken);

                if (!exists)
                {
                    context.Set<Event>().Add(eventItem);
                }
            }

            await context.SaveChangesAsync(cancellationToken);
        }));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
