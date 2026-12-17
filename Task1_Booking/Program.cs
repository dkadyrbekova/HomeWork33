//using Task1_Booking;

//var booking1 = new Booking(
//    1,
//    "Алия",
//    "Room A",
//    DateTimeOffset.Now.AddMinutes(-30),
//    DateTimeOffset.Now.AddMinutes(30),
//    DateTime.Now);

//Console.WriteLine(booking1);
//Console.WriteLine($"Длительность: {booking1.GetDuration()}");
//Console.WriteLine($"Активно сейчас: {booking1.IsActive()}");

//// Проверка пересечения с разными часовыми поясами (+03:00 и +06:00)
//var mskBooking = new Booking(
//    2,
//    "Иван",
//    "Room A",
//    new DateTimeOffset(2026, 12, 20, 12, 0, 0, TimeSpan.FromHours(3)),
//    new DateTimeOffset(2026, 12, 20, 13, 0, 0, TimeSpan.FromHours(3)),
//    DateTime.Now);

//var localBooking = new Booking(
//    3,
//    "Данияр",
//    "Room A",
//    new DateTimeOffset(2026, 12, 20, 15, 30, 0, TimeSpan.FromHours(6)),
//    new DateTimeOffset(2026, 12, 20, 16, 30, 0, TimeSpan.FromHours(6)),
//    DateTime.Now);

//Console.WriteLine($"Есть пересечение: {mskBooking.HasConflict(localBooking)}");


using Task1_Booking;

var builder = new BookingBuilder();
var manager = BookingManager.Instance;

builder.SetEmployee("John");
builder.SetRoom("Conference Room A");
builder.SetStartTime(DateTimeOffset.Now.AddHours(2));
builder.SetEndTime(DateTimeOffset.Now.AddHours(3));
Booking firstBooking = builder.Build();
manager.AddBooking(firstBooking);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Меню бронирования");
    Console.WriteLine("1. Создать бронирование");
    Console.WriteLine("2. Показать все бронирования");
    Console.WriteLine("3. Показать активные бронирования");
    Console.WriteLine("4. Найти бронирование по ID");
    Console.WriteLine("5. Удалить бронирование");
    Console.WriteLine("6. Выход");
    Console.Write("Выберите пункт: ");

    string? choice = Console.ReadLine();
    Console.WriteLine();

    if (choice == "1")
    {
        builder.Reset();

        Console.Write("Имя сотрудника: ");
        string employee = Console.ReadLine() ?? "";
        builder.SetEmployee(employee);

        Console.Write("Название комнаты: ");
        string room = Console.ReadLine() ?? "";
        builder.SetRoom(room);

        Console.Write("Время начала (например 2026-12-17 15:00 +06:00): ");
        if (!DateTimeOffset.TryParse(Console.ReadLine(), out DateTimeOffset start))
        {
            Console.WriteLine("Неверный формат даты.");
            continue;
        }
        builder.SetStartTime(start);

        Console.Write("Время окончания (например 2026-12-17 16:00 +06:00): ");
        if (!DateTimeOffset.TryParse(Console.ReadLine(), out DateTimeOffset end))
        {
            Console.WriteLine("Неверный формат даты.");
            continue;
        }
        builder.SetEndTime(end);

        try
        {
            Booking booking = builder.Build();
            manager.AddBooking(booking);
            Console.WriteLine($"Бронирование создано! ID: {booking.Id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
    else if (choice == "2")
    {
        var all = manager.GetAllBookings();
        if (all.Count == 0)
        {
            Console.WriteLine("Бронирований нет.");
        }
        else
        {
            foreach (var b in all)
            {
                Console.WriteLine(b);
                Console.WriteLine($"  Длительность: {b.GetDuration()}, Активно: {b.IsActive()}, Создано: {b.CreatedAt}");
            }
        }
    }
    else if (choice == "3")
    {
        var active = manager.GetActiveBookings();
        if (active.Count == 0)
        {
            Console.WriteLine("Активных бронирований нет.");
        }
        else
        {
            foreach (var b in active)
            {
                Console.WriteLine(b);
                Console.WriteLine($"  Длительность: {b.GetDuration()}, Создано: {b.CreatedAt}");
            }
        }
    }
    else if (choice == "4")
    {
        Console.Write("Введите ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Неверный ID.");
            continue;
        }

        Booking? found = manager.GetBooking(id);
        if (found is null)
        {
            Console.WriteLine("Бронирование не найдено.");
        }
        else
        {
            Console.WriteLine(found);
            Console.WriteLine($"  Длительность: {found.GetDuration()}, Активно: {found.IsActive()}, Создано: {found.CreatedAt}");
        }
    }
    else if (choice == "5")
    {
        Console.Write("Введите ID для удаления: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Неверный ID.");
            continue;
        }

        bool removed = manager.RemoveBooking(id);
        if (removed)
        {
            Console.WriteLine("Бронирование удалено.");
        }
        else
        {
            Console.WriteLine("Бронирование с таким ID не найдено.");
        }
    }
    else if (choice == "6")
    {
        Console.WriteLine("Выход.");
        break;
    }
    else
    {
        Console.WriteLine("Неверный пункт меню.");
    }
}