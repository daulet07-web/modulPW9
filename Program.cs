using System;
using System.Collections.Generic;
using System.Linq;
//фасад
class RoomBookingSystem
{
    public bool CheckAvailability(int roomNumber)
    {
        Console.WriteLine($"[Бронирование] Проверка доступности номера {roomNumber}...");
        return true;
    }

    public string BookRoom(int roomNumber, string guestName)
    {
        string id = $"ROOM-{roomNumber}-{DateTime.Now:yyyyMMddHHmm}";
        Console.WriteLine($"[Бронирование] Номер {roomNumber} забронирован для {guestName}. ID: {id}");
        return id;
    }

    public void CancelBooking(string id) =>
        Console.WriteLine($"[Бронирование] Бронь {id} отменена.");
}

class RestaurantSystem
{
    public string BookTable(string guestName, int seats, DateTime time)
    {
        string id = $"TBL-{seats}-{time:HHmm}";
        Console.WriteLine($"[Ресторан] Стол на {seats} чел. для {guestName} в {time:HH:mm}. ID: {id}");
        return id;
    }

    public void OrderFood(string tableId, List<string> dishes) =>
        Console.WriteLine($"[Ресторан] Заказ для стола {tableId}: {string.Join(", ", dishes)}");

    public void CancelTableBooking(string tableId) =>
        Console.WriteLine($"[Ресторан] Бронь стола {tableId} отменена.");
}

class EventManagementSystem
{
    public string BookConferenceHall(string hallName, int capacity)
    {
        string id = $"EVT-{hallName}-{capacity}";
        Console.WriteLine($"[Мероприятия] Зал '{hallName}' ({capacity} мест). ID: {id}");
        return id;
    }

    public void OrderEquipment(string eventId, List<string> equipment) =>
        Console.WriteLine($"[Мероприятия] Оборудование для {eventId}: {string.Join(", ", equipment)}");

    public void CancelEvent(string eventId) =>
        Console.WriteLine($"[Мероприятия] Мероприятие {eventId} отменено.");
}

class CleaningService
{
    public void ScheduleCleaning(int roomNumber, DateTime time) =>
        Console.WriteLine($"[Уборка] Уборка номера {roomNumber} назначена на {time:HH:mm}");

    public void RequestImmediateCleaning(int roomNumber) =>
        Console.WriteLine($"[Уборка] Срочная уборка номера {roomNumber} по запросу!");
}

class HotelFacade
{
    private readonly RoomBookingSystem _rooms = new();
    private readonly RestaurantSystem _restaurant = new();
    private readonly EventManagementSystem _events = new();
    private readonly CleaningService _cleaning = new();

    public (string roomId, string tableId) CheckInWithServices(
        string guestName, int roomNumber, List<string> dishes)
    {
        Console.WriteLine("\nЗаселение гостя со всеми услугами");
        if (!_rooms.CheckAvailability(roomNumber))
            throw new InvalidOperationException($"Номер {roomNumber} недоступен");
        string roomId = _rooms.BookRoom(roomNumber, guestName);
        string tableId = _restaurant.BookTable(guestName, 2, DateTime.Now.AddHours(1));
        if (dishes.Count > 0) _restaurant.OrderFood(tableId, dishes);
        _cleaning.ScheduleCleaning(roomNumber, DateTime.Now.AddHours(8));
        Console.WriteLine($"Гость {guestName} заселён. Номер: {roomId}, Стол: {tableId}");
        return (roomId, tableId);
    }

    public string OrganizeEvent(string hallName, int capacity,
        List<string> participants, List<string> equipment)
    {
        Console.WriteLine("\nОрганизация мероприятия");
        string eventId = _events.BookConferenceHall(hallName, capacity);
        _events.OrderEquipment(eventId, equipment);
        int roomNum = 101;
        foreach (var name in participants) _rooms.BookRoom(roomNum++, name);
        Console.WriteLine($"Мероприятие {eventId} организовано для {participants.Count} участников.");
        return eventId;
    }

    public string BookTableWithTaxi(string guestName, int seats, string address)
    {
        Console.WriteLine("\nБронирование стола + такси");
        string tableId = _restaurant.BookTable(guestName, seats, DateTime.Now.AddHours(2));
        Console.WriteLine($"[Такси] Заказ с адреса '{address}' для {guestName}.");
        Console.WriteLine($"Стол: {tableId}, такси вызвано.");
        return tableId;
    }

    public void CancelAllBookings(string roomId, string? tableId = null, string? eventId = null)
    {
        Console.WriteLine("\nОтмена всех бронирований");
        _rooms.CancelBooking(roomId);
        if (tableId != null) _restaurant.CancelTableBooking(tableId);
        if (eventId != null) _events.CancelEvent(eventId);
    }

    public void RequestCleaning(int roomNumber) =>
        _cleaning.RequestImmediateCleaning(roomNumber);
}
//компоновщик
abstract class OrganizationComponent
{
    public string Name { get; protected set; }
    protected OrganizationComponent(string name) => Name = name;

    public abstract void Display(int depth = 0);
    public abstract decimal GetBudget();
    public abstract int GetHeadcount();
    public abstract OrganizationComponent? Find(string name);
    public abstract IEnumerable<Employee> GetAllEmployees();
}

class Employee : OrganizationComponent
{
    public string Position { get; }
    public decimal Salary { get; private set; }

    public Employee(string name, string position, decimal salary) : base(name)
    {
        Position = position;
        Salary = salary;
    }

    public void UpdateSalary(decimal newSalary)
    {
        Console.WriteLine($"  Зарплата {Name}: {Salary:C} → {newSalary:C}");
        Salary = newSalary;
    }

    public override void Display(int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($"{indent}+-- {Name} [{Position}] — {Salary:C}");
    }

    public override decimal GetBudget() => Salary;
    public override int GetHeadcount() => 1;

    public override OrganizationComponent? Find(string name) =>
        Name.Equals(name, StringComparison.OrdinalIgnoreCase) ? this : null;

    public override IEnumerable<Employee> GetAllEmployees() { yield return this; }
}

class Contractor : Employee
{
    public string ContractEnd { get; }

    public Contractor(string name, string position, decimal fee, string contractEnd)
        : base(name, position, fee) => ContractEnd = contractEnd;

    public override void Display(int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($"{indent}+-- [КОНТРАКТОР] {Name} [{Position}] до {ContractEnd}");
    }

    public override decimal GetBudget() => 0; 
    public override int GetHeadcount() => 0; 
}

class Department : OrganizationComponent
{
    private readonly List<OrganizationComponent> _children = new();

    public Department(string name) : base(name) { }

    public void Add(OrganizationComponent c) => _children.Add(c);
    public void Remove(OrganizationComponent c) => _children.Remove(c);

    public override void Display(int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($"{indent}[{Name}] бюджет: {GetBudget():C}, штат: {GetHeadcount()} чел.");
        foreach (var child in _children) child.Display(depth + 1);
    }

    public override decimal GetBudget() => _children.Sum(c => c.GetBudget());
    public override int GetHeadcount() => _children.Sum(c => c.GetHeadcount());

    public override OrganizationComponent? Find(string name)
    {
        if (Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return this;
        foreach (var child in _children)
        {
            var result = child.Find(name);
            if (result != null) return result;
        }
        return null;
    }

    public override IEnumerable<Employee> GetAllEmployees() =>
        _children.SelectMany(c => c.GetAllEmployees());
}

class Program
{
    static void Main()
    {
        Console.WriteLine("патерн 1-фасад");

        var hotel = new HotelFacade();

        var (roomId, tableId) = hotel.CheckInWithServices(
            "Иван Петров", 205,
            new List<string> { "Стейк", "Вино", "Тирамису" });

        hotel.RequestCleaning(205);

        hotel.OrganizeEvent(
            "Зал Арлекино", 50,
            new List<string> { "Анна", "Борис", "Виктор" },
            new List<string> { "Проектор", "Флипчарт" });

        hotel.BookTableWithTaxi("Мария Сидорова", 4, "ул. Ленина, 10");

        hotel.CancelAllBookings(roomId, tableId);

        Console.WriteLine("патерн 2-компоновщик");
        var ceo = new Employee("Алексей Громов", "CEO", 500_000);
        var devLead = new Employee("Дмитрий Ковалёв", "Lead Developer", 250_000);
        var dev1 = new Employee("Ольга Синицына", "Developer", 150_000);
        var dev2 = new Employee("Пётр Журавлёв", "Developer", 140_000);
        var hrHead = new Employee("Светлана Орлова", "HR Director", 180_000);
        var freelance = new Contractor("Иван Быков", "QA Engineer", 80_000, "31.12.2025");

        var devDept = new Department("Разработка");
        devDept.Add(devLead);
        devDept.Add(dev1);
        devDept.Add(dev2);
        devDept.Add(freelance);

        var hrDept = new Department("HR");
        hrDept.Add(hrHead);

        var company = new Department("TechCorp");
        company.Add(ceo);
        company.Add(devDept);
        company.Add(hrDept);

        Console.WriteLine("\nСтруктура компании");
        company.Display();

        Console.WriteLine("\nПовышение зарплаты");
        dev1.UpdateSalary(170_000);
        Console.WriteLine($"Новый бюджет разработки: {devDept.GetBudget():C}");

        Console.WriteLine("\nПоиск сотрудника");
        if (company.Find("Ольга Синицына") is Employee e)
            Console.WriteLine($"Найден: {e.Name}, {e.Position}, {e.Salary:C}");

        Console.WriteLine("\nСотрудники отдела разработки");
        foreach (var emp in devDept.GetAllEmployees())
            Console.WriteLine($"  • {emp.Name} — {emp.Position}");
    }
}