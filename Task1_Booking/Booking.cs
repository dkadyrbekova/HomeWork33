namespace Task1_Booking;

public class Booking
{
    public int Id { get; set; }
    public string EmployeeName { get; set; }
    public string RoomName { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public DateTime CreatedAt { get; set; }

    public Booking(int id, string employeeName, string roomName, DateTimeOffset startTime, DateTimeOffset endTime, DateTime createdAt)
    {
        if (endTime <= startTime)
        {
            throw new Exception("Время окончания должно быть позже времени начала.");
        }

        Id = id;
        EmployeeName = employeeName;
        RoomName = roomName;
        StartTime = startTime;
        EndTime = endTime;
        CreatedAt = createdAt;
    }
public TimeSpan GetDuration()
    {
        return EndTime - StartTime;
    }

    public bool IsActive()
    {
        DateTimeOffset now = DateTimeOffset.Now;
        return now >= StartTime && now <= EndTime;
    }

    public bool HasConflict(Booking other)
    {
        // DateTimeOffset при сравнении автоматически учитывает часовые смещения
        return StartTime < other.EndTime && other.StartTime < EndTime;
    }

    public override string ToString()
    {
        return $"ID: {Id}, Сотрудник: {EmployeeName}, Комната: {RoomName}, Начало: {StartTime}, Конец: {EndTime}";
    }
}