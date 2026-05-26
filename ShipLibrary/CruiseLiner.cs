namespace ShipLibrary;

public class CruiseLiner : Ship
{
    public int OccupiedSeats { get; private set; }
    public int FreeSeats { get; private set; }

    public CruiseLiner(string name, string homePort,
        double displacement, string captainFullName,
        int crewCount, DateTime launchDate, double enginePower,
        int occupiedSeats, int freeSeats)
        : base(name, "Cruise Liner", homePort, displacement,
              captainFullName, crewCount, launchDate, enginePower)
    {
        OccupiedSeats = occupiedSeats;
        FreeSeats = freeSeats;
    }

    public void BookSeats(int count)
    {
        if (count <= FreeSeats)
        {
            OccupiedSeats += count;
            FreeSeats -= count;
        }
    }

    public override string GetInfo()
    {
        return base.GetInfo() +
               $", Passengers: {OccupiedSeats}, Free seats: {FreeSeats}";
    }
}
