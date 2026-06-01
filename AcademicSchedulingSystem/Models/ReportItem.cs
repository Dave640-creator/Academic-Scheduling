namespace AcademicSchedulingSystem.Models;

public class ReportItem
{
    public int Id { get; set; }
    public string ReportType { get; set; } = "";
    public string Filter { get; set; } = "";
    public string Summary { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
