using Microsoft.EntityFrameworkCore;
using InternHub.Api.Data;
using InternHub.Api.Models;

namespace InternHub.Api.Endpoints;

public record CreateApplicationRequest(
    string Company,
    string JobTitle,
    DateOnly? Deadline,
    DateOnly? DateSent,
    string? JobUrl,
    string? Notes);
public record UpdateApplicationRequest(
    string Company,
    string JobTitle,
    ApplicationStatus Status,
    DateOnly? Deadline,
    DateOnly? DateSent,
    string? JobUrl,
    string? Notes);
public static class ApplicationEndpoints
{
    public static void MapApplicationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/applications");

        group.MapGet("/", async (AppDbContext db) =>
            await db.Applications
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync());

        group.MapPost("/", async (CreateApplicationRequest request, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(request.Company) ||
                string.IsNullOrWhiteSpace(request.JobTitle))
            {
                return Results.BadRequest("Company and JobTitle are required.");
            }

            var application = new InternshipApplication
            {
                Company = request.Company.Trim(),
                JobTitle = request.JobTitle.Trim(),
                Deadline = request.Deadline,
                DateSent = request.DateSent,
                JobUrl = request.JobUrl,
                Notes = request.Notes
            };

            db.Applications.Add(application);
            await db.SaveChangesAsync();

            return Results.Created($"/applications/{application.Id}", application);
        });
        group.MapPut("/{id:int}", async (int id, UpdateApplicationRequest request, AppDbContext db) =>
{
    var application = await db.Applications.FindAsync(id);
    if (application is null)
    {
        return Results.NotFound();
    }

    if (string.IsNullOrWhiteSpace(request.Company) ||
        string.IsNullOrWhiteSpace(request.JobTitle))
    {
        return Results.BadRequest("Company and JobTitle are required.");
    }

    application.Company = request.Company.Trim();
    application.JobTitle = request.JobTitle.Trim();
    application.Status = request.Status;
    application.Deadline = request.Deadline;
    application.DateSent = request.DateSent;
    application.JobUrl = request.JobUrl;
    application.Notes = request.Notes;

    await db.SaveChangesAsync();
    return Results.Ok(application);
});

group.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
{
    var application = await db.Applications.FindAsync(id);
    if (application is null)
    {
        return Results.NotFound();
    }

    db.Applications.Remove(application);
    await db.SaveChangesAsync();
    return Results.NoContent();
});
    }
}