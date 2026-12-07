using Microsoft.EntityFrameworkCore;
using SuiviCandidatures.Api.Data;
using SuiviCandidatures.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=candidatures.db"));
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Crée la base SQLite au premier démarrage (suffisant pour la session 1).
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/candidatures", async (AppDbContext db, StatutCandidature? statut) =>
{
    var query = db.Candidatures.AsQueryable();
    if (statut is not null) query = query.Where(c => c.Statut == statut);
    return await query.OrderBy(c => c.DateLimite).ToListAsync();
});

app.MapGet("/candidatures/{id:int}", async (int id, AppDbContext db) =>
    await db.Candidatures.FindAsync(id) is { } c ? Results.Ok(c) : Results.NotFound());

app.MapPost("/candidatures", async (CandidatureDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Entreprise) || string.IsNullOrWhiteSpace(dto.Poste))
        return Results.BadRequest("Entreprise et poste sont requis.");

    var candidature = new Candidature
    {
        Entreprise = dto.Entreprise.Trim(),
        Poste = dto.Poste.Trim(),
        LienOffre = dto.LienOffre,
        DateLimite = dto.DateLimite,
        DateEnvoi = dto.DateEnvoi,
        Statut = dto.Statut,
        Notes = dto.Notes
    };
    db.Candidatures.Add(candidature);
    await db.SaveChangesAsync();
    return Results.Created($"/candidatures/{candidature.Id}", candidature);
});

app.MapPut("/candidatures/{id:int}", async (int id, CandidatureDto dto, AppDbContext db) =>
{
    var candidature = await db.Candidatures.FindAsync(id);
    if (candidature is null) return Results.NotFound();
    if (string.IsNullOrWhiteSpace(dto.Entreprise) || string.IsNullOrWhiteSpace(dto.Poste))
        return Results.BadRequest("Entreprise et poste sont requis.");

    candidature.Entreprise = dto.Entreprise.Trim();
    candidature.Poste = dto.Poste.Trim();
    candidature.LienOffre = dto.LienOffre;
    candidature.DateLimite = dto.DateLimite;
    candidature.DateEnvoi = dto.DateEnvoi;
    candidature.Statut = dto.Statut;
    candidature.Notes = dto.Notes;
    candidature.DateModification = DateTime.UtcNow;
    await db.SaveChangesAsync();
    return Results.Ok(candidature);
});

app.MapDelete("/candidatures/{id:int}", async (int id, AppDbContext db) =>
{
    var candidature = await db.Candidatures.FindAsync(id);
    if (candidature is null) return Results.NotFound();
    db.Candidatures.Remove(candidature);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// Le cœur du projet, issu de la validation : ne plus oublier une relance
// ni manquer une date limite.
app.MapGet("/rappels", async (AppDbContext db) =>
{
    var maintenant = DateTime.UtcNow;
    var candidatures = await db.Candidatures.ToListAsync();
    return new
    {
        RelancesDues = candidatures.Where(c => c.RelanceDue(maintenant)),
        DatesLimitesProches = candidatures.Where(c => c.DateLimiteProche(maintenant))
    };
});

// --- Suivi pendant le stage : heures, journal, objectifs, évaluations ---

app.MapGet("/heures", async (AppDbContext db) =>
    await db.EntreesHeures.OrderByDescending(h => h.Date).ToListAsync());

app.MapPost("/heures", async (EntreeHeuresDto dto, AppDbContext db) =>
{
    if (dto.Heures <= 0 || dto.Heures > 24)
        return Results.BadRequest("Les heures doivent être entre 0 et 24.");
    var entree = new EntreeHeures { Date = dto.Date, Heures = dto.Heures, Notes = dto.Notes };
    db.EntreesHeures.Add(entree);
    await db.SaveChangesAsync();
    return Results.Created($"/heures/{entree.Id}", entree);
});

app.MapGet("/heures/resume", async (AppDbContext db, double heuresRequises = 0) =>
{
    var total = await db.EntreesHeures.SumAsync(h => (double?)h.Heures) ?? 0;
    return new { TotalHeures = total, HeuresRequises = heuresRequises, Reste = Math.Max(0, heuresRequises - total) };
});

app.MapGet("/journal", async (AppDbContext db) =>
    await db.EntreesJournal.OrderByDescending(j => j.Date).ToListAsync());

app.MapPost("/journal", async (EntreeJournalDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Taches))
        return Results.BadRequest("Les tâches sont requises.");
    var entree = new EntreeJournal
    {
        Date = dto.Date, Taches = dto.Taches.Trim(),
        Apprentissages = dto.Apprentissages, Difficultes = dto.Difficultes
    };
    db.EntreesJournal.Add(entree);
    await db.SaveChangesAsync();
    return Results.Created($"/journal/{entree.Id}", entree);
});

app.MapGet("/objectifs", async (AppDbContext db) => await db.Objectifs.ToListAsync());

app.MapPost("/objectifs", async (ObjectifDto dto, AppDbContext db) =>
{
    var objectif = new Objectif { Titre = dto.Titre.Trim(), Progression = Math.Clamp(dto.Progression, 0, 100) };
    db.Objectifs.Add(objectif);
    await db.SaveChangesAsync();
    return Results.Created($"/objectifs/{objectif.Id}", objectif);
});

app.MapGet("/evaluations", async (AppDbContext db) =>
    await db.Evaluations.OrderByDescending(e => e.Date).ToListAsync());

app.MapPost("/evaluations", async (EvaluationDto dto, AppDbContext db) =>
{
    var evaluation = new Evaluation
    {
        Type = dto.Type, Date = dto.Date,
        AutoEvaluation = dto.AutoEvaluation,
        CommentairesSuperviseur = dto.CommentairesSuperviseur
    };
    db.Evaluations.Add(evaluation);
    await db.SaveChangesAsync();
    return Results.Created($"/evaluations/{evaluation.Id}", evaluation);
});

app.Run();
