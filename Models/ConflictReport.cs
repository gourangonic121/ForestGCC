using System.ComponentModel.DataAnnotations;

namespace WokhaConflictPortal.Models;

public enum IncidentType
{
    ElephantSighting,
    CropDamage,
    PropertyDamage,
    HumanInjury,
    ElephantInjury,
    CorridorMovement,
    Other
}

public enum SeverityLevel
{
    Low,
    Medium,
    High,
    Critical
}

public enum ResponseStatus
{
    New,
    FieldTeamAssigned,
    UnderObservation,
    Mitigated,
    Closed
}

public class ConflictReport
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string LocationName { get; set; } = string.Empty;

    [Range(26.0, 27.0)]
    public double Latitude { get; set; }

    [Range(94.0, 95.0)]
    public double Longitude { get; set; }

    [Required]
    public IncidentType IncidentType { get; set; }

    [Required]
    public SeverityLevel Severity { get; set; }

    [Required]
    public ResponseStatus Status { get; set; } = ResponseStatus.New;

    [DataType(DataType.DateTime)]
    public DateTime ReportedAt { get; set; } = DateTime.Now;

    [Range(0, 200)]
    public int ElephantCount { get; set; }

    [Range(0, 1000)]
    public decimal CropAreaAffectedHectares { get; set; }

    [StringLength(120)]
    public string? ReportedBy { get; set; }

    [StringLength(120)]
    public string? ResponseTeam { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }
}
