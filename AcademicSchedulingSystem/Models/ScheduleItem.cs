namespace AcademicSchedulingSystem.Models;

public class ScheduleItem
{
    public int Id { get; set; }
    public string Subject { get; set; } = "";
    public string Instructor { get; set; } = "";
    public string Room { get; set; } = "";
    public string Day { get; set; } = "";
    public string StartTime { get; set; } = "";
    public string EndTime { get; set; } = "";
    public bool HasConflict { get; set; }
    public string ConflictMessage { get; set; } = "No Conflict";
}
