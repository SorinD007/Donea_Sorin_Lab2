using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Donea_Sorin_Lab2.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// CONTEXTUL DE APLICA?IE (pentru entit??ile din laborator: Book, Author, Borrowing etc.)
builder.Services.AddDbContext<Donea_Sorin_Lab2Context>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("Donea_Sorin_Lab2Context") ??
throw new InvalidOperationException("Connection string 'Donea_Sorin_Lab2Context' not found.")));

// CONTEXTUL DE IDENTITATE (pentru tabelele Identity: Users, Roles etc.)
builder.Services.AddDbContext<LibraryIdentityContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("Donea_Sorin_Lab2Context") ??
throw new InvalidOperationException("Connection string 'Donea_Sorin_Lab2Context' not found.")));

// SERVICIILE DE IDENTITATE
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
.AddEntityFrameworkStores<LibraryIdentityContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();