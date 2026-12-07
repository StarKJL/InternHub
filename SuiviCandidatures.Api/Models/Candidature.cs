namespace SuiviCandidatures.Api.Models;

public enum StatutCandidature
{
    APostuler,
    Envoyee,
    RelanceAFaire,
    Entrevue,
    Offre,
    Refus
}

public class Candidature
{
    public int Id { get; set; }
    public string Entreprise { get; set; } = string.Empty;
    public string Poste { get; set; } = string.Empty;
    public string? LienOffre { get; set; }
    public DateTime? DateLimite { get; set; }
    public DateTime? DateEnvoi { get; set; }
    public StatutCandidature Statut { get; set; } = StatutCandidature.APostuler;
    public string? Notes { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public DateTime DateModification { get; set; } = DateTime.UtcNow;

    // Une relance est due 7 jours après l'envoi, sans réponse.
    // C'est le problème vécu en validation : une relance oubliée.
    public bool RelanceDue(DateTime maintenant) =>
        Statut == StatutCandidature.Envoyee
        && DateEnvoi is not null
        && DateEnvoi.Value.AddDays(7) <= maintenant;

    public bool DateLimiteProche(DateTime maintenant) =>
        Statut == StatutCandidature.APostuler
        && DateLimite is not null
        && DateLimite.Value >= maintenant
        && DateLimite.Value <= maintenant.AddDays(3);
}

public record CandidatureDto(
    string Entreprise,
    string Poste,
    string? LienOffre,
    DateTime? DateLimite,
    DateTime? DateEnvoi,
    StatutCandidature Statut,
    string? Notes);
