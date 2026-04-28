namespace WokhaConflictPortal.Models;

public static class SeedReports
{
    public static IEnumerable<ConflictReport> Create()
    {
        var now = DateTime.Now;

        return new[]
        {
            new ConflictReport
            {
                LocationName = "Wokha town fringe",
                Latitude = 26.0982,
                Longitude = 94.2584,
                IncidentType = IncidentType.ElephantSighting,
                Severity = SeverityLevel.Medium,
                Status = ResponseStatus.UnderObservation,
                ReportedAt = now.AddHours(-8),
                ElephantCount = 6,
                ReportedBy = "Range office",
                ResponseTeam = "Rapid response unit",
                Notes = "Herd observed near settlement edge; movement direction north-east."
            },
            new ConflictReport
            {
                LocationName = "Doyang reservoir belt",
                Latitude = 26.2205,
                Longitude = 94.2527,
                IncidentType = IncidentType.CorridorMovement,
                Severity = SeverityLevel.Low,
                Status = ResponseStatus.UnderObservation,
                ReportedAt = now.AddDays(-1),
                ElephantCount = 11,
                ResponseTeam = "Monitoring patrol",
                Notes = "Likely seasonal corridor movement."
            },
            new ConflictReport
            {
                LocationName = "Bhandari agricultural block",
                Latitude = 26.0067,
                Longitude = 94.1052,
                IncidentType = IncidentType.CropDamage,
                Severity = SeverityLevel.High,
                Status = ResponseStatus.FieldTeamAssigned,
                ReportedAt = now.AddDays(-2),
                ElephantCount = 9,
                CropAreaAffectedHectares = 2.4m,
                ReportedBy = "Village council",
                ResponseTeam = "Compensation assessment team",
                Notes = "Paddy and banana plots affected; verification pending."
            }
        };
    }
}
