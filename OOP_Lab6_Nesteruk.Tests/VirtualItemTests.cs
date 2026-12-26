using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using VirtualItemShop;

namespace OOP_Lab6_Nesteruk.Tests
{
    [TestClass]
    public class VirtualItemTests
    {
        private VirtualItem item;

        // Виконується перед кожним тест-методом (Arrange спільної частини).
        [TestInitialize]
        public void Setup()
        {
            item = new VirtualItem("Sword", ItemRarity.RARE, 200, 100, true);
        }

        // Виконується після кожного тест-методу.
        [TestCleanup]
        public void Cleanup()
        {
            item = null;
        }

        // ---------- Властивості: секції set з перевірками ----------

        [TestMethod]
        public void Name_ValidValue_IsSet()
        {
            // Arrange / Act
            item.Name = "Shield";
            // Assert
            Assert.AreEqual("Shield", item.Name);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("A")]
        [DataRow("Sword123")]
        [DataRow("   ")]
        public void Name_InvalidValue_ThrowsArgumentException(string badName)
        {
            Assert.ThrowsException<ArgumentException>(() => item.Name = badName);
        }

        [TestMethod]
        [DataRow(-1.0)]
        [DataRow(-100.0)]
        public void Price_Negative_ThrowsArgumentOutOfRange(double badPrice)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => item.Price = badPrice);
        }

        [TestMethod]
        [DataRow(-10)]
        [DataRow(150)]
        public void Durability_OutOfRange_ThrowsArgumentOutOfRange(int badDurability)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => item.Durability = badDurability);
        }

        [TestMethod]
        public void Rarity_InvalidEnum_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => item.Rarity = (ItemRarity)99);
        }

        // ---------- Нестатичні методи поведінки ----------

        [TestMethod]
        public void Use_WhenDurabilityEnough_DecreasesByTen()
        {
            // Arrange
            int before = item.Durability;
            // Act
            bool result = item.Use();
            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(before - 10, item.Durability);
            Assert.AreEqual(1, item.UsesCount);
        }

        [TestMethod]
        public void Use_WhenDurabilityTooLow_ReturnsFalse()
        {
            // Arrange
            item.Durability = 5;
            // Act
            bool result = item.Use();
            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(5, item.Durability);
        }

        [TestMethod]
        public void Repair_DoesNotExceedHundred()
        {
            // Arrange
            item.Durability = 90;
            // Act
            bool result = item.Repair(50);
            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(100, item.Durability);
        }

        [TestMethod]
        public void Enchant_IncreasesRarityByOne()
        {
            // Arrange  (item.Rarity == RARE)
            // Act
            bool result = item.Enchant();
            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(ItemRarity.EPIC, item.Rarity);
        }

        [TestMethod]
        public void Enchant_WhenMaxRarity_ReturnsFalse()
        {
            // Arrange
            item.Rarity = ItemRarity.MYTHIC;
            // Act
            bool result = item.Enchant();
            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(ItemRarity.MYTHIC, item.Rarity);
        }

        [TestMethod]
        public void SellPrice_ComputedCorrectly()
        {
            // Arrange: price 200, rarity RARE(2) -> *2.0, durability 100 -> *1.0
            // Act
            double sell = item.SellPrice;
            // Assert
            Assert.AreEqual(400.0, sell, 0.001);
        }

        // ---------- Статичні методи ----------

        [TestMethod]
        public void CreatedCount_IncrementsWhenObjectCreated()
        {
            // Arrange
            int before = VirtualItem.CreatedCount;
            // Act
            var created = new VirtualItem();
            // Assert
            Assert.AreEqual(before + 1, VirtualItem.CreatedCount);
        }

        [TestMethod]
        public void Currency_InvalidValue_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => VirtualItem.Currency = "  ");
        }

        [TestMethod]
        public void FailedParse_DoesNotIncrementCreatedCount()
        {
            // Arrange
            int before = VirtualItem.CreatedCount;
            // Act: невдалий Parse через некоректне ім'я (кидає виняток у секції set)
            VirtualItem.TryParse("Sw;Rare;250;80;yes", out VirtualItem _);
            // Assert: лічильник не змінився
            Assert.AreEqual(before, VirtualItem.CreatedCount);
        }

        [TestMethod]
        public void OnObjectRemoved_DecrementsCreatedCount()
        {
            // Arrange
            var temp = new VirtualItem();
            int before = VirtualItem.CreatedCount;
            // Act
            VirtualItem.OnObjectRemoved();
            // Assert
            Assert.AreEqual(before - 1, VirtualItem.CreatedCount);
        }

        [TestMethod]
        public void Price_NaN_ThrowsArgumentOutOfRange()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => item.Price = double.NaN);
        }

        [TestMethod]
        public void MoreValuable_ReturnsItemWithHigherSellPrice()
        {
            // Arrange
            var cheap = new VirtualItem("Bow", ItemRarity.COMMON, 100, 50, true);   // 50
            var expensive = new VirtualItem("Staff", ItemRarity.EPIC, 500, 100, true); // 1250
            // Act
            var result = VirtualItem.MoreValuable(cheap, expensive);
            // Assert
            Assert.AreSame(expensive, result);
        }

        [TestMethod]
        public void Parse_ValidString_ReturnsCorrectItem()
        {
            // Act
            var parsed = VirtualItem.Parse("Shield;Epic;500;100;no");
            // Assert
            Assert.AreEqual("Shield", parsed.Name);
            Assert.AreEqual(ItemRarity.EPIC, parsed.Rarity);
            Assert.AreEqual(500, parsed.Price, 0.001);
            Assert.AreEqual(100, parsed.Durability);
            Assert.IsFalse(parsed.IsTradable);
        }

        [TestMethod]
        [DataRow("too;few")]
        [DataRow("Shield;WrongRarity;500;100;no")]
        [DataRow("Shield;Epic;abc;100;no")]
        [DataRow("Shield;Epic;500;xx;no")]
        [DataRow("Shield;Epic;500;100;maybe")]
        public void Parse_InvalidString_ThrowsFormatException(string bad)
        {
            Assert.ThrowsException<FormatException>(() => VirtualItem.Parse(bad));
        }

        [TestMethod]
        public void Parse_EmptyString_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => VirtualItem.Parse("   "));
        }

        [TestMethod]
        public void TryParse_ValidString_ReturnsTrue()
        {
            // Act
            bool ok = VirtualItem.TryParse("Ring;Common;120;50;yes", out VirtualItem result);
            // Assert
            Assert.IsTrue(ok);
            Assert.IsNotNull(result);
            Assert.AreEqual("Ring", result.Name);
        }

        [TestMethod]
        public void TryParse_InvalidString_ReturnsFalse()
        {
            // Act
            bool ok = VirtualItem.TryParse("just some text", out VirtualItem result);
            // Assert
            Assert.IsFalse(ok);
            Assert.IsNull(result);
        }

        [TestMethod]
        public void ToString_And_Parse_RoundTrip()
        {
            // Act
            string text = item.ToString();
            var restored = VirtualItem.Parse(text);
            // Assert
            Assert.AreEqual(item.Name, restored.Name);
            Assert.AreEqual(item.Rarity, restored.Rarity);
            Assert.AreEqual(item.Price, restored.Price, 0.001);
            Assert.AreEqual(item.Durability, restored.Durability);
            Assert.AreEqual(item.IsTradable, restored.IsTradable);
        }
    }
}
