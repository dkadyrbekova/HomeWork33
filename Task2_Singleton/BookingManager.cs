using System.Xml.Linq;
using Task1_Booking;

namespace Task2_Singleton;

public class BookingManager
{
    private static BookingManager? _instance;
    private static readonly object _lock = new object();

    private List<Booking> _bookings = new List<Booking>();

    // Запрещаем создание через обычный конструктор
    private BookingManager()
    {
    }

    // Потокобезопасное статическое свойство Instance
    public static BookingManager Instance
    {
        get
        {
            lock (_lock)
            {
                if (_instance is null)
                {
                    _instance = new BookingManager();
                }

                return _instance;
            }
        }
    }

    public void AddBooking(Booking booking)
    {
        foreach (var existing in _bookings)
        {
            if (existing.RoomName == booking.RoomName && existing.HasConflict(booking))
            {
                throw new Exception($"Комната '{booking.RoomName}' уже занята в это время.");
            }
        }

        _bookings.Add(booking);
    }

    public bool RemoveBooking(int id)
    {
        Booking? booking = GetBooking(id);
        if (booking is null)
        {
            return false;
        }

        _bookings.Remove(booking);
        return true;
    }

    public Booking? GetBooking(int id)
    {
        foreach (var booking in _bookings)
        {
            if (booking.Id == id)
            {
                return booking;
            }
        }

        return null;
    }

    public List<Booking> GetAllBookings()
    {
        return _bookings;
    }

    public List<Booking> GetActiveBookings()
    {
        List<Booking> active = new List<Booking>();

        foreach (var booking in _bookings)
        {
            if (booking.IsActive())
            {
                active.Add(booking);
            }
        }

        return active;
    }
}