namespace AcademicSchedulingSystem.Models;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Capacity { get; set; }
    public string Type { get; set; } = "Lecture";
    public string Status { get; set; } = "Available";
}
