namespace ShipLibrary;

public class Ship
{
    public string Name { get; set; }
    public string Type { get; set; }
    public string HomePort { get; set; }
    public double Displacement { get; set; }   // водотоннажність
    public string CaptainFullName { get; set; }
    public int CrewCount { get; set; }
    public DateTime LaunchDate { get; set; }
    public double EnginePower { get; set; }    // кВт
    public double CurrentSpeed { get; private set; }

    // Конструктор
    public Ship(string name, string type, string homePort,
        double displacement, string captainFullName,
        int crewCount, DateTime launchDate, double enginePower)
    {
        Name = name;
        Type = type;
        HomePort = homePort;
        Displacement = displacement;
        CaptainFullName = captainFullName;
        CrewCount = crewCount;
        LaunchDate = launchDate;
        EnginePower = enginePower;
        CurrentSpeed = 0;
    }

    // Зміна швидкості
    public void ChangeSpeed(double delta)
    {
        CurrentSpeed += delta;
        if (CurrentSpeed < 0)
            CurrentSpeed = 0;
    }

    public virtual string GetInfo()
    {
        return $"Ship: {Name}, Type: {Type}, Port: {HomePort}, Speed: {CurrentSpeed} kn";
    }
}
