using EventEase.Data;
using Microsoft.EntityFrameworkCore;

builder.Services.AddDbContext<EventEaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));