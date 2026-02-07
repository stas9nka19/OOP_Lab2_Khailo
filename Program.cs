using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

public enum SmartphoneBrand
{
    Apple,
    Samsung,
    Xiaomi,
    Google,
    OnePlus
}

public class Smartphone
{
    private string _modelName = string.Empty;
    private SmartphoneBrand _brand;
    private double _cpuFrequency;
    private int _ram;
    private int _storage;
    private DateTime _releaseDate;
    private int _batteryCapacity;

    public string ModelName
    {
        get => _modelName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Назва не може бути порожньою.");
            if (value.Length < 5 || value.Length > 40)
                throw new ArgumentException("Назва має містити 5–40 символів.");
            if (!Regex.IsMatch(value, @"^[a-zA-Z0-9\s]+$"))
                throw new ArgumentException("Дозволені лише латинські літери, цифри та пробіли.");
            _modelName = value;
        }
    }

    public SmartphoneBrand Brand
    {
        get => _brand;
        set
        {
            if (!Enum.IsDefined(typeof(SmartphoneBrand), value))
                throw new ArgumentException("Некоректний бренд.");
            _brand = value;
        }
    }

    public double CpuFrequency
    {
        get => _cpuFrequency;
        set
        {
            if (value < 1.0 || value > 4.0)
                throw new ArgumentException("CPU має бути 1.0–4.0 ГГц.");
            _cpuFrequency = value;
        }
    }

    public int RAM
    {
        get => _ram;
        set
        {
            if (value < 2 || value > 24)
                throw new ArgumentException("RAM 2–24 ГБ.");
            _ram = value;
        }
    }

    public int Storage
    {
        get => _storage;
        set
        {
            if (value < 32 || value > 1024)
                throw new ArgumentException("Памʼять 32–1024 ГБ.");
            _storage = value;
        }
    }

    public DateTime ReleaseDate
    {
        get => _releaseDate;
        set
        {
            if (value > DateTime.Now)
                throw new ArgumentException("Дата релізу не може бути у майбутньому.");
            _releaseDate = value;
        }
    }

    public int BatteryCapacity
    {
        get => _batteryCapacity;
        set
        {
            if (value < 2000 || value > 8000)
                throw new ArgumentException("Акумулятор 2000–8000 мА·год.");
            _batteryCapacity = value;
        }
    }

    public decimal LaunchPrice { get; private set; }

    public void SetLaunchPrice(decimal price)
    {
        if (price <= 0)
            throw new ArgumentException("Ціна має бути більше 0.");
        LaunchPrice = price;
    }

    public bool InBasket { get; private set; }

    public int Age => DateTime.Now.Year - ReleaseDate.Year;

    // ===== КОНСТРУКТОРИ =====

    // 1. Без параметрів
    public Smartphone()
    {
        ModelName = "Default Model";
        Brand = SmartphoneBrand.Apple;
        CpuFrequency = 2.0;
        RAM = 4;
        Storage = 64;
        BatteryCapacity = 3000;
        ReleaseDate = DateTime.Now.AddYears(-1);
        LaunchPrice = 500;
        Console.WriteLine("✔ Викликано конструктор БЕЗ параметрів");
    }

    // 2. Повний конструктор
    public Smartphone(string model, SmartphoneBrand brand, double cpu, int ram,
                      int storage, int battery, DateTime release, decimal price)
    {
        ModelName = model;
        Brand = brand;
        CpuFrequency = cpu;
        RAM = ram;
        Storage = storage;
        BatteryCapacity = battery;
        ReleaseDate = release;
        SetLaunchPrice(price);
        Console.WriteLine("✔ Викликано конструктор З УСІМА параметрами");
    }

    // 3. Через виклик іншого конструктора
    public Smartphone(string model, SmartphoneBrand brand) : this()
    {
        ModelName = model;
        Brand = brand;
        Console.WriteLine("✔ Викликано конструктор через this()");
    }

    // ===== ПЕРЕВАНТАЖЕНІ МЕТОДИ =====

    public void YearsSinceRelease()
    {
        Console.WriteLine($"{ModelName}: років з релізу — {Age}");
    }

    public void YearsSinceRelease(DateTime date)
    {
        int age = date.Year - ReleaseDate.Year;
        if (date < ReleaseDate.AddYears(age)) age--;
        Console.WriteLine($"{ModelName}: років з релізу на {date:d} — {age}");
    }

    public int YearsSinceRelease(bool returnValue)
    {
        return Age;
    }

    public void PrintInfo(int index)
    {
        Console.WriteLine($"{index,-3} {ModelName,-25} {Brand,-10} {RAM,-5} {Storage,-7} {LaunchPrice}$ {(InBasket ? "[У кошику]" : "")}");
    }

    public void AddToBasket()
    {
        InBasket = true;
        Console.WriteLine($"{ModelName} додано до кошика");
    }

    public void RemoveFromBasket()
    {
        InBasket = false;
        Console.WriteLine($"{ModelName} видалено з кошика");
    }
}

class Program
{
    static List<Smartphone> phones = new List<Smartphone>();
    static Random rnd = new Random();

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\n--- МЕНЮ ---");
            Console.WriteLine("1 - Додати об'єкт");
            Console.WriteLine("2 - Переглянути всі об'єкти");
            Console.WriteLine("3 - Знайти об'єкт");
            Console.WriteLine("4 - Продемонструвати поведінку");
            Console.WriteLine("5 - Видалити об'єкт");
            Console.WriteLine("0 - Вийти");
            Console.Write("Ваш вибір: ");

            switch (Console.ReadLine())
            {
                case "1": AddPhone(); break;
                case "2": ShowAll(); break;
                case "3": FindPhone(); break;
                case "4": DemonstrateBehavior(); break;
                case "5": DeletePhone(); break;
                case "0": return;
                default: Console.WriteLine("Невірний пункт меню."); break;
            }
        }
    }

    static void AddPhone()
    {
        try
        {
            Smartphone p;
            int constructor = rnd.Next(1, 4);

            if (constructor == 1)
                p = new Smartphone();
            else if (constructor == 2)
                p = new Smartphone("Galaxy 21", SmartphoneBrand.Samsung, 3.0, 8, 256, 4500, new DateTime(2021, 3, 1), 900);
            else
                p = new Smartphone("iPhone 13", SmartphoneBrand.Apple);

            Console.WriteLine($"➡ Використано конструктор №{constructor}");

            Console.Write("Введіть модель (Enter — не змінювати): ");
            string s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s)) p.ModelName = s;

            phones.Add(p);
            Console.WriteLine("✔ Смартфон додано");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Помилка: {ex.Message}");
        }
    }

    static void ShowAll()
    {
        if (phones.Count == 0)
        {
            Console.WriteLine("Список порожній.");
            return;
        }

        Console.WriteLine("№   Модель                     Бренд      RAM   Storage Ціна");
        for (int i = 0; i < phones.Count; i++)
            phones[i].PrintInfo(i + 1);
    }

    static void FindPhone()
    {
        Console.Write("Введіть бренд: ");
        string brand = Console.ReadLine();

        bool found = false;
        foreach (var p in phones)
        {
            if (p.Brand.ToString().Equals(brand, StringComparison.OrdinalIgnoreCase))
            {
                p.PrintInfo(1);
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("Нічого не знайдено.");
    }

    static void DemonstrateBehavior()
    {
        if (phones.Count == 0) return;

        Smartphone p = phones[0];

        p.YearsSinceRelease();
        p.YearsSinceRelease(DateTime.Now.AddYears(-1));
        Console.WriteLine($"Років з релізу (числом): {p.YearsSinceRelease(true)}");
    }

    static void DeletePhone()
    {
        if (phones.Count == 0) return;
        phones.RemoveAt(0);
        Console.WriteLine("Обʼєкт видалено.");
    }
}