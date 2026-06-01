using AcademicSchedulingSystem.Models;

namespace AcademicSchedulingSystem.Services;

public class AppDataService
{
    public List<User> Users { get; } = new()
    {
        new User { Id = 1, FullName = "System Admin", Email = "admin@school.com", Password = "admin123", Role = "Admin", ProgramOrDepartment = "Administration" },
        new User { Id = 2, FullName = "Prof. Maria Cruz", Email = "teacher@school.com", Password = "teacher123", Role = "Teacher", ProgramOrDepartment = "Computer Science" },
        new User { Id = 3, FullName = "Juan Dela Cruz", Email = "student@school.com", Password = "student123", Role = "Student", ProgramOrDepartment = "BSIT" }
    };

    public List<Instructor> Instructors { get; } = new()
    {
        new Instructor { Id = 1, Name = "Prof. Maria Cruz", Department = "Computer Science", Status = "Active", TotalSchedules = 2 },
        new Instructor { Id = 2, Name = "Prof. Carlo Reyes", Department = "Mathematics", Status = "Active", TotalSchedules = 1 }
    };

    public List<Room> Rooms { get; } = new()
    {
        new Room { Id = 1, Name = "Lab 201", Capacity = 40, Type = "Computer Lab", Status = "Available" },
        new Room { Id = 2, Name = "Room 305", Capacity = 35, Type = "Lecture", Status = "Available" },
        new Room { Id = 3, Name = "Room 101", Capacity = 30, Type = "Lecture", Status = "Maintenance" }
    };

    public List<ScheduleItem> Schedules { get; } = new()
    {
        new ScheduleItem { Id = 1, Subject = "Web Systems", Instructor = "Prof. Maria Cruz", Room = "Lab 201", Day = "Monday", StartTime = "08:00", EndTime = "10:00" },
        new ScheduleItem { Id = 2, Subject = "Discrete Math", Instructor = "Prof. Carlo Reyes", Room = "Room 305", Day = "Monday", StartTime = "09:00", EndTime = "11:00" }
    };

    public List<Announcement> Announcements { get; } = new()
    {
        new Announcement { Id = 1, Title = "Schedule Encoding Reminder", Message = "Teachers must complete schedule updates before Friday.", TargetRole = "Teacher" },
        new Announcement { Id = 2, Title = "Viewing of Updated Schedules", Message = "Students may now check the weekly schedule dashboard.", TargetRole = "Student" }
    };

    public List<ReportItem> Reports { get; } = new()
    {
        new ReportItem { Id = 1, ReportType = "Conflicts", Filter = "All", Summary = "1 overlapping room conflict detected in draft schedules." }
    };

    public AppDataService()
    {
        RecalculateConflicts();
    }

    public User? ValidateUser(string email, string password)
        => Users.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && x.Password == password);

    public bool EmailExists(string email)
        => Users.Any(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public void AddUser(User user)
    {
        user.Id = Users.Any() ? Users.Max(x => x.Id) + 1 : 1;
        Users.Add(user);
    }

    public void AddSchedule(ScheduleItem item)
    {
        item.Id = Schedules.Any() ? Schedules.Max(x => x.Id) + 1 : 1;
        Schedules.Add(item);
        RecalculateConflicts();
    }

    public void AddAnnouncement(Announcement item)
    {
        item.Id = Announcements.Any() ? Announcements.Max(x => x.Id) + 1 : 1;
        item.PostedAt = DateTime.Now;
        Announcements.Insert(0, item);
    }

    public void AddReport(ReportItem item)
    {
        item.Id = Reports.Any() ? Reports.Max(x => x.Id) + 1 : 1;
        item.CreatedAt = DateTime.Now;
        Reports.Insert(0, item);
    }

    public void AddInstructor(Instructor instructor)
    {
        instructor.Id = Instructors.Any() ? Instructors.Max(x => x.Id) + 1 : 1;
        Instructors.Add(instructor);
    }

    public void AddRoom(Room room)
    {
        room.Id = Rooms.Any() ? Rooms.Max(x => x.Id) + 1 : 1;
        Rooms.Add(room);
    }

    public void RecalculateConflicts()
    {
        foreach (var s in Schedules)
        {
            s.HasConflict = false;
            s.ConflictMessage = "No Conflict";
        }

        for (int i = 0; i < Schedules.Count; i++)
        {
            for (int j = i + 1; j < Schedules.Count; j++)
            {
                var a = Schedules[i];
                var b = Schedules[j];
                if (a.Day != b.Day) continue;
                if (!IsOverlapping(a.StartTime, a.EndTime, b.StartTime, b.EndTime)) continue;

                if (a.Room == b.Room)
                {
                    a.HasConflict = b.HasConflict = true;
                    a.ConflictMessage = b.ConflictMessage = "Room double booked";
                }
                else if (a.Instructor == b.Instructor)
                {
                    a.HasConflict = b.HasConflict = true;
                    a.ConflictMessage = b.ConflictMessage = "Instructor conflict";
                }
            }
        }
    }

    private static bool IsOverlapping(string startA, string endA, string startB, string endB)
    {
        var a1 = TimeOnly.Parse(startA);
        var a2 = TimeOnly.Parse(endA);
        var b1 = TimeOnly.Parse(startB);
        var b2 = TimeOnly.Parse(endB);
        return a1 < b2 && b1 < a2;
    }
}
