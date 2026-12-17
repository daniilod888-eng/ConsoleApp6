using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Random random = new Random();

// 1
PrintSquare(4, '#');

// 2
Console.WriteLine(IsPalindrome(1221));
Console.WriteLine(IsPalindrome(7854));

// 3
int[] original = { 1, 2, 6, -1, 88, 7, 6 };
int[] filter = { 6, 88, 7 };
int[] filtered = FilterArray(original, filter);

for (int i = 0; i < filtered.Length; i++)
{
    Console.Write(filtered[i]);
    if (i < filtered.Length - 1) Console.Write(" ");
}
Console.WriteLine();

// 4
WebSite site = new WebSite();
site.Input();
site.Print();

// 5
Journal journal = new Journal();
journal.Input();
journal.Print();

// 6
Store store = new Store();
store.Input();
store.Print();

// 7
Reservoir tank = new Reservoir(100, "Сталь", false);
tank.Fill(60);
tank.Fill(50);
tank.Empty();
Console.WriteLine("Об'єм: " + tank.GetVolume() + ", Матеріал: " + tank.GetMaterial() + ", Заповнений: " + tank.IsFull());

// 1
void PrintSquare(int side, char symbol)
{
    for (int i = 0; i < side; i++)
    {
        for (int j = 0; j < side; j++)
        {
            Console.Write(symbol);
        }
        Console.WriteLine();
    }
}

// 2
bool IsPalindrome(int number)
{
    if (number < 0) return false;

    int temp = number;
    int reversed = 0;

    while (temp > 0)
    {
        int digit = temp % 10;
        reversed = reversed * 10 + digit;
        temp /= 10;
    }

    return number == reversed;
}

// 3
int[] FilterArray(int[] source, int[] filter)
{
    int[] temp = new int[source.Length];
    int count = 0;

    for (int i = 0; i < source.Length; i++)
    {
        bool isBlocked = false;
        for (int j = 0; j < filter.Length; j++)
        {
            if (source[i] == filter[j])
            {
                isBlocked = true;
                break;
            }
        }

        if (!isBlocked)
        {
            temp[count] = source[i];
            count++;
        }
    }

    int[] result = new int[count];
    for (int i = 0; i < count; i++)
    {
        result[i] = temp[i];
    }

    return result;
}

// 4
class WebSite
{
    private string name = "";
    private string url = "";
    private string description = "";
    private string ip = "";

    public void Input()
    {
        Console.Write("Назва сайту: ");
        name = Console.ReadLine() ?? "";
        Console.Write("Шлях до сайту: ");
        url = Console.ReadLine() ?? "";
        Console.Write("Опис сайту: ");
        description = Console.ReadLine() ?? "";
        Console.Write("IP-адреса: ");
        ip = Console.ReadLine() ?? "";
    }

    public void Print()
    {
        Console.WriteLine("Назва: " + name);
        Console.WriteLine("Шлях: " + url);
        Console.WriteLine("Опис: " + description);
        Console.WriteLine("IP: " + ip);
    }

    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public string GetUrl() { return url; }
    public void SetUrl(string value) { url = value; }

    public string GetDescription() { return description; }
    public void SetDescription(string value) { description = value; }

    public string GetIp() { return ip; }
    public void SetIp(string value) { ip = value; }
}

// 5
class Journal
{
    private string name = "";
    private int year;
    private string description = "";
    private string phone = "";
    private string email = "";

    public void Input()
    {
        Console.Write("Назва журналу: ");
        name = Console.ReadLine() ?? "";

        try
        {
            Console.Write("Рік заснування: ");
            year = Convert.ToInt32(Console.ReadLine());
        }
        catch (FormatException)
        {
            Console.WriteLine("Некоректний рік, встановлено 0.");
            year = 0;
        }

        Console.Write("Опис журналу: ");
        description = Console.ReadLine() ?? "";
        Console.Write("Телефон: ");
        phone = Console.ReadLine() ?? "";
        Console.Write("Email: ");
        email = Console.ReadLine() ?? "";
    }

    public void Print()
    {
        Console.WriteLine("Назва: " + name);
        Console.WriteLine("Рік: " + year);
        Console.WriteLine("Опис: " + description);
        Console.WriteLine("Телефон: " + phone);
        Console.WriteLine("Email: " + email);
    }

    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public int GetYear() { return year; }
    public void SetYear(int value) { year = value; }

    public string GetDescription() { return description; }
    public void SetDescription(string value) { description = value; }

    public string GetPhone() { return phone; }
    public void SetPhone(string value) { phone = value; }

    public string GetEmail() { return email; }
    public void SetEmail(string value) { email = value; }
}

// 6
class Store
{
    private string name = "";
    private string address = "";
    private string description = "";
    private string phone = "";
    private string email = "";

    public void Input()
    {
        Console.Write("Назва магазину: ");
        name = Console.ReadLine() ?? "";
        Console.Write("Адреса: ");
        address = Console.ReadLine() ?? "";
        Console.Write("Опис профілю: ");
        description = Console.ReadLine() ?? "";
        Console.Write("Телефон: ");
        phone = Console.ReadLine() ?? "";
        Console.Write("Email: ");
        email = Console.ReadLine() ?? "";
    }

    public void Print()
    {
        Console.WriteLine("Назва: " + name);
        Console.WriteLine("Адреса: " + address);
        Console.WriteLine("Опис: " + description);
        Console.WriteLine("Телефон: " + phone);
        Console.WriteLine("Email: " + email);
    }

    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public string GetAddress() { return address; }
    public void SetAddress(string value) { address = value; }

    public string GetDescription() { return description; }
    public void SetDescription(string value) { description = value; }

    public string GetPhone() { return phone; }
    public void SetPhone(string value) { phone = value; }

    public string GetEmail() { return email; }
    public void SetEmail(string value) { email = value; }
}

// 7
class Reservoir
{
    private double volume;
    private double currentAmount;
    private string material;
    private bool isFull;

    public Reservoir(double volume)
    {
        this.volume = volume;
        this.material = "Невідомо";
        this.currentAmount = 0;
        this.isFull = false;
    }

    public Reservoir(double volume, string material)
    {
        this.volume = volume;
        this.material = material;
        this.currentAmount = 0;
        this.isFull = false;
    }

    public Reservoir(double volume, string material, bool isFull)
    {
        this.volume = volume;
        this.material = material;
        this.isFull = isFull;
        this.currentAmount = isFull ? volume : 0;
    }

    public void Fill(double amount)
    {
        if (amount <= 0) return;

        try
        {
            if (currentAmount + amount > volume)
            {
                throw new InvalidOperationException("Переповнення резервуара!");
            }

            currentAmount += amount;
            if (currentAmount == volume)
                isFull = true;
        }
        catch (InvalidOperationException ex)
        {
            currentAmount = volume;
            isFull = true;
            Console.WriteLine(ex.Message + " Заповнено до максимуму.");
        }
    }

    public void Empty()
    {
        currentAmount = 0;
        isFull = false;
    }

    public double GetVolume() { return volume; }
    public string GetMaterial() { return material; }
    public bool IsFull() { return isFull; }
}