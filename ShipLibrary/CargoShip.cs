namespace ShipLibrary;

public class CargoShip : Ship
{
    public string CargoType { get; set; }
    public double CargoCapacity { get; set; } // тонни

    public CargoShip(string name, string homePort,
        double displacement, string captainFullName,
        int crewCount, DateTime launchDate, double enginePower,
        string cargoType, double cargoCapacity)
        : base(name, "Cargo Ship", homePort, displacement,
              captainFullName, crewCount, launchDate, enginePower)
    {
        CargoType = cargoType;
        CargoCapacity = cargoCapacity;
    }

    public override string GetInfo()
    {
        return base.GetInfo() +
               $", Cargo: {CargoType}, Capacity: {CargoCapacity} t";
    }
}
