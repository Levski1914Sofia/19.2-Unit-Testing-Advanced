namespace TestProject_Present_Bag
{
    using System;
    using NUnit.Framework;
    using RepairShop;

    [TestFixture]
    public class GarageTests
    {
        private Garage garage;
        [SetUp]
        public void SetUp()
        {
            this.garage = new Garage("Best Garage", 3);
        }
        [Test]
        public void AddCar_ValidCar_IncreasesCarsInGarage()
        {
            Car car = new Car("Audi", 2);
            this.garage.AddCar(car);
            Assert.That(this.garage.CarsInGarage, Is.EqualTo(1));
        }
        [Test]
        public void AddCar_NoMechanicAvailable_ThrowsInvalidOperationException()
        {
            Garage smallGarage = new Garage("Small Garage", 1);
            smallGarage.AddCar(new Car("Audi", 2));
            Assert.That(() => smallGarage.AddCar(new Car("BMW", 1)), Throws.TypeOf<InvalidOperationException>());
        }
        [Test]
        public void FixCar_ExistingModel_SetsNumberOfIssuesToZero()
        {
            Car car = new Car("Audi", 3);
            this.garage.AddCar(car);
            Car fixedCar = this.garage.FixCar("Audi");
            Assert.That(fixedCar.NumberOfIssues, Is.EqualTo(0));
            Assert.That(fixedCar.IsFixed, Is.True);
        }
        [Test]
        public void FixCar_InvalidModel_ThrowsInvalidOperationException()
        {
            this.garage.AddCar(new Car("Audi", 3));
            Assert.That(() => this.garage.FixCar("Unknown"), Throws.TypeOf<InvalidOperationException>());
        }
        [Test]
        public void RemoveFixedCar_FixedCarsExist_RemovesThemAndReturnsCount()
        {
            this.garage.AddCar(new Car("Audi", 2));
            this.garage.AddCar(new Car("BMW", 1));
            this.garage.AddCar(new Car("Opel", 4));
            this.garage.FixCar("Audi");
            this.garage.FixCar("BMW");
            int removed = this.garage.RemoveFixedCar();
            Assert.That(removed, Is.EqualTo(2));
            Assert.That(this.garage.CarsInGarage, Is.EqualTo(1));
        }
        [Test]
        public void RemoveFixedCar_NoFixedCars_ThrowsInvalidOperationException()
        {
            this.garage.AddCar(new Car("Audi", 2));
            Assert.That(() => this.garage.RemoveFixedCar(), Throws.TypeOf<InvalidOperationException>());
        }
        [Test]
        public void Report_ReturnsCorrectReportForNotFixedCars()
        {
            this.garage.AddCar(new Car("Audi", 2));
            this.garage.AddCar(new Car("BMW", 0));
            this.garage.AddCar(new Car("Opel", 1));
            string report = this.garage.Report();
            Assert.That(report, Is.EqualTo("There are 2 which are not fixed: Audi, Opel."));
        }
    }
}