namespace Presents.Tests
{
    using System;
    using NUnit.Framework;

    [TestFixture]
    public class BagTests
    {
        private Bag bag;
        private Present present;
        [SetUp]
        public void SetUp()
        {
            this.bag = new Bag();
            this.present = new Present("Teddy Bear", 5.5);
        }
        [Test]
        public void Create_NullPresent_ThrowsArgumentNullException()
        {
            Assert.That(() => this.bag.Create(null), Throws.TypeOf<ArgumentNullException>());
        }
        [Test]
        public void Create_ExistingPresent_ThrowsInvalidOperationException()
        {
            this.bag.Create(this.present);
            Assert.That(() => this.bag.Create(this.present), Throws.TypeOf<InvalidOperationException>());
        }
        [Test]
        public void Create_ValidPresent_ReturnsCorrectMessage()
        {
            string result = this.bag.Create(this.present);
            Assert.That(result, Is.EqualTo("Successfully added present Teddy Bear."));
        }
        [Test]
        public void Create_ValidPresent_IncreasesCount()
        {
            this.bag.Create(this.present);
            Assert.That(this.bag.GetPresents().Count, Is.EqualTo(1));
        }
        [Test]
        public void Remove_ExistingPresent_ReturnsTrueAndDecreasesCount()
        {
            this.bag.Create(this.present);
            bool result = this.bag.Remove(this.present);
            Assert.That(result, Is.True);
            Assert.That(this.bag.GetPresents().Count, Is.EqualTo(0));
        }
        [Test]
        public void Remove_NonExistingPresent_ReturnsFalse()
        {
            bool result = this.bag.Remove(this.present);
            Assert.That(result, Is.False);
        }
        [Test]
        public void GetPresentWithLeastMagic_ReturnsPresentWithLowestMagic()
        {
            Present strong = new Present("Robot", 10);
            Present weak = new Present("Ball", 1);
            this.bag.Create(strong);
            this.bag.Create(weak);
            Present result = this.bag.GetPresentWithLeastMagic();
            Assert.That(result, Is.SameAs(weak));
        }
        [Test]
        public void GetPresent_ExistingName_ReturnsPresent()
        {
            this.bag.Create(this.present);
            Present result = this.bag.GetPresent("Teddy Bear");
            Assert.That(result, Is.SameAs(this.present));
        }
        [Test]
        public void GetPresent_NonExistingName_ReturnsNull()
        {
            Present result = this.bag.GetPresent("Unknown");
            Assert.That(result, Is.Null);
        }
        [Test]
        public void GetPresents_ReturnsAllAddedPresents()
        {
            Present second = new Present("Car", 3);
            this.bag.Create(this.present);
            this.bag.Create(second);
            Assert.That(this.bag.GetPresents(), Is.EquivalentTo(new[] { this.present, second }));
        }
    }
}