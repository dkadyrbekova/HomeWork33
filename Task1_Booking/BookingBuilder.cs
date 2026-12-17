namespace Task1_Booking;

public class BookingBuilder
{
    private static int _nextId = 1;

    private string? _employeeName;
    private string? _roomName;
    private DateTimeOffset? _startTime;
    private DateTimeOffset? _endTime;

    public void SetEmployee(string name)
    {
        _employeeName = name;
    }

    public void SetRoom(string roomName)
    {
        _roomName = roomName;
    }

    public void SetStartTime(DateTimeOffset start)
    {
        _startTime = start;
    }

    public void SetEndTime(DateTimeOffset end)
    {
        _endTime = end;
    }

    public void Reset()
    {
        _employeeName = null;
        _roomName = null;
        _startTime = null;
        _endTime = null;
    }

    public Booking Build()
    {
        if (string.IsNullOrWhiteSpace(_employeeName))
        {
            throw new Exception("Не указано имя сотрудника.");
        }

        if (string.IsNullOrWhiteSpace(_roomName))
        {
            throw new Exception("Не указано название комнаты.");
        }

        if (_startTime is null || _endTime is null)
        {
            throw new Exception("Не указано время начала или окончания.");
        }

        if (_endTime.Value <= _startTime.Value)
        {
            throw new Exception("Время окончания должно быть позже времени начала.");
        }

        Booking booking = new Booking(
            _nextId,
            _employeeName,
            _roomName,
            _startTime.Value,
            _endTime.Value,
            DateTime.Now);

        _nextId++;
        return booking;
    }
}