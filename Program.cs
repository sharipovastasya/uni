using System.Data;

public interface IPoverable
{
    bool IsOn { get; }
    void TurnOn();
    void TurnOff();
}

public class Device : IPoverable
{
    private static int _createdCount;
    public static int CreatedCount => _createdCount;
    public string Model { get; }
    public int Charge { get; private set; }
    public bool IsOn { get; private set; }
    public Device(string model, int charge)
    {
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Запишите модель правильно", nameof(model));
        if (charge < 0 || charge > 100)
            throw new ArgumentOutOfRangeException(nameof(charge), "Заряд должен быть в диапазоне 0-100");
        Model = model.Trim();
        Charge= charge;
        _createdCount++;
    }

    public void TurnOn()
    {
        if (IsOn)
            throw new InvalidOperationException("Камера уже включена");
        if (Charge == 0)
            throw new InvalidOperationException("Аккумулятор разряжен");
        IsOn = true;
    }
    public void TurnOff()
    {
        if (!IsOn)
            throw new InvalidOperationException("Камера уже выключена");
        IsOn= false;
    }
    
    public void Recharge(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Зарядка должна быть больше 0!");
        Charge = Math.Min(100, Charge + amount);
    }

    protected void CanUse(int cost)
    {
        if (!IsOn)
            throw new InvalidOperationException("Камера выключена!");
        if (Charge < cost)
            throw new InvalidOperationException("Недостаточно заряда");
    }

    protected void Spend(int cost)
    {
        CanUse(cost);
        Charge -= cost;
    }
}

public class Camera : Device
{
    private static readonly int[] AlISO = { 100, 200, 400, 800, 1600, 3200, 6400 };
    private static readonly string[] AlWb = { "Auto", "Daylight", "Clowdy" };
    private const int FlashCharge = 10;
    private readonly List<string> _photos = new List<string>();

    public int ISO { get; private set; } = 100;
    public string WhiteBalance {  get; private set; }
    public bool FlashEnabled {  get; private set; }
    public int MaxShots { get; }
    public int 
}

