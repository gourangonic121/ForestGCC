using WokhaConflictPortal.Models;

namespace WokhaConflictPortal.ViewModels;

public class DashboardViewModel
{
    public IReadOnlyList<ConflictReport> Reports { get; set; } = Array.Empty<ConflictReport>();

    public int TotalReports => Reports.Count;

    public int ActiveReports => Reports.Count(report => report.Status is not ResponseStatus.Closed);

    public int HighRiskReports => Reports.Count(report => report.Severity is SeverityLevel.High or SeverityLevel.Critical);

    public int ElephantsTracked => Reports.Sum(report => report.ElephantCount);

    public ConflictReport NewReport { get; set; } = new();
}
