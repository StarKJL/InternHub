namespace SuiviCandidatures.Api.Models;

public class EntreeHeures
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public double Heures { get; set; }
    public string? Notes { get; set; }
}

public class EntreeJournal
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string Taches { get; set; } = string.Empty;
    public string? Apprentissages { get; set; }
    public string? Difficultes { get; set; }
}

public class Objectif
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public int Progression { get; set; } // 0 à 100
}

public enum TypeEvaluation { MiStage, Finale }

public class Evaluation
{
    public int Id { get; set; }
    public TypeEvaluation Type { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string? AutoEvaluation { get; set; }
    public string? CommentairesSuperviseur { get; set; }
}

public record EntreeHeuresDto(DateTime Date, double Heures, string? Notes);
public record EntreeJournalDto(DateTime Date, string Taches, string? Apprentissages, string? Difficultes);
public record ObjectifDto(string Titre, int Progression);
public record EvaluationDto(TypeEvaluation Type, DateTime Date, string? AutoEvaluation, string? CommentairesSuperviseur);
