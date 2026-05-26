using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShipLibrary;

namespace ShipLibraryTests;

[TestClass]
public class ShipTests
{
    [TestMethod]
    public void ChangeSpeed_ShouldIncreaseSpeed()
    {
        Ship ship = new Ship("Test", "TestType", "Kyiv",
            1000, "Captain", 10, DateTime.Now, 500);

        ship.ChangeSpeed(20);

        Assert.AreEqual(20, ship.CurrentSpeed);
    }

    [TestMethod]
    public void SpeedCannotBeNegative()
    {
        Ship ship = new Ship("Test", "TestType", "Kyiv",
            1000, "Captain", 10, DateTime.Now, 500);

        ship.ChangeSpeed(-10);

        Assert.AreEqual(0, ship.CurrentSpeed);
    }

    [TestMethod]
    public void CargoShipCreation()
    {
        CargoShip ship = new CargoShip("Cargo", "Odessa",
            10000, "Captain", 20, DateTime.Now, 1000,
            "Oil", 5000);

        Assert.AreEqual("Oil", ship.CargoType);
    }

    [TestMethod]
    public void CruiseBookingSeats()
    {
        CruiseLiner liner = new CruiseLiner("Liner", "Rome",
            50000, "Captain", 100, DateTime.Now, 2000,
            100, 50);

        liner.BookSeats(20);

        Assert.AreEqual(120, liner.OccupiedSeats);
        Assert.AreEqual(30, liner.FreeSeats);
    }
}
