using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Donea_Sorin_Lab2.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorization(options =>
{
    // Eroarea 1 & 2 & 3: Eliminare tag-uri cite_start și
    options.AddPolicy("AdminPolicy", policy => // Definirea politicii AdminPolicy
    policy.RequireRole("Admin"));
});
// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    // Eroarea 1 & 2 & 3: Eliminare tag-uri cite_start și
    options.Conventions.AuthorizeFolder("/Books"); // Toate Books necesită autentificare
    options.Conventions.AllowAnonymousToPage("/Books/Index"); // Excepție Index
    options.Conventions.AllowAnonymousToPage("/Books/Details"); // Excepție Details
    options.Conventions.AuthorizeFolder("/Members", "AdminPolicy"); // Members necesită Admin 

    // **SARGINA 1: Adăugarea autorizării pentru Publishers și Categories**
    options.Conventions.AuthorizeFolder("/Publishers", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/Categories", "AdminPolicy");
});

// CONTEXTUL DE APLICA?IE (pentru entit??ile din laborator: Book, Author, Borrowing etc.)
builder.Services.AddDbContext<Donea_Sorin_Lab2Context>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("Donea_Sorin_Lab2Context") ??
throw new InvalidOperationException("Connection string 'Donea_Sorin_Lab2Context' not found.")));

// CONTEXTUL DE IDENTITATE (pentru tabelele Identity: Users, Roles etc.)
builder.Services.AddDbContext<LibraryIdentityContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("Donea_Sorin_Lab2Context") ??
throw new InvalidOperationException("Connection string 'Donea_Sorin_Lab2Context' not found.")));

// SERVICIILE DE IDENTITATE
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
options.SignIn.RequireConfirmedAccount = true)
.AddRoles<IdentityRole>() // Adăugarea suportului pentru roluri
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