using ShipLibrary;

class Program
{
    static void Main()
    {
        CargoShip cargo = new CargoShip(
            "Titan Cargo", "Odessa", 50000,
            "Ivan Petrenko", 25,
            new DateTime(2015, 5, 10), 20000,
            "Cars", 20000);

        cargo.ChangeSpeed(25);
        Console.WriteLine(cargo.GetInfo());

        CruiseLiner liner = new CruiseLiner(
            "Sea Dream", "Barcelona", 70000,
            "John Smith", 150,
            new DateTime(2018, 3, 20), 30000,
            2000, 500);

        liner.BookSeats(200);
        liner.ChangeSpeed(30);
        Console.WriteLine(liner.GetInfo());
    }
}
