namespace AcademicSchedulingSystem.Models;

public class Instructor
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Department { get; set; } = "";
    public string Status { get; set; } = "Active";
    public int TotalSchedules { get; set; }
}
