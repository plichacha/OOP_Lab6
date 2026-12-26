using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using VirtualItemShop;

namespace OOP_Lab6_Nesteruk.Tests
{
    /// <summary>
    /// Lab-6: тести методів колекції ItemCollection (List&lt;T&gt;),
    /// які не залежать від введення/виведення.
    /// </summary>
    [TestClass]
    public class ItemCollectionTests
    {
        private ItemCollection shop;
        private VirtualItem sword, shield, bow;

        [TestInitialize]
        public void Setup()
        {
            shop = new ItemCollection();
            sword = new VirtualItem("Sword", ItemRarity.RARE, 200, 100, true);
            shield = new VirtualItem("Shield", ItemRarity.EPIC, 300, 80, false);
            bow = new VirtualItem("Bow", ItemRarity.RARE, 150, 90, true);
        }

        [TestMethod]
        public void Add_IncreasesCount()
        {
            shop.Add(sword);
            shop.Add(shield);
            Assert.AreEqual(2, shop.Count);
        }

        [TestMethod]
        public void Contains_ExistingItem_ReturnsTrue()
        {
            shop.Add(sword);
            Assert.IsTrue(shop.Contains(sword));
            Assert.IsFalse(shop.Contains(shield));
        }

        [TestMethod]
        public void FindByName_ExistingName_ReturnsItem()
        {
            shop.Add(sword);
            shop.Add(shield);
            VirtualItem found = shop.FindByName("shield");   // регістр не важливий
            Assert.IsNotNull(found);
            Assert.AreEqual("Shield", found.Name);
        }

        [TestMethod]
        public void FindByName_MissingName_ReturnsNull()
        {
            shop.Add(sword);
            Assert.IsNull(shop.FindByName("Staff"));
        }

        [TestMethod]
        public void FindAllByRarity_ReturnsMatching()
        {
            shop.Add(sword);
            shop.Add(shield);
            shop.Add(bow);
            List<VirtualItem> rare = shop.FindAllByRarity(ItemRarity.RARE);
            Assert.AreEqual(2, rare.Count);
        }

        [TestMethod]
        public void Remove_ExistingItem_RemovesIt()
        {
            shop.Add(sword);
            shop.Add(shield);
            bool removed = shop.Remove(sword);
            Assert.IsTrue(removed);
            Assert.AreEqual(1, shop.Count);
            Assert.IsFalse(shop.Contains(sword));
        }

        [TestMethod]
        public void RemoveByName_RemovesAllMatching()
        {
            shop.Add(new VirtualItem("Bow", ItemRarity.COMMON, 10, 50, false));
            shop.Add(bow);
            shop.Add(sword);
            int removed = shop.RemoveByName("Bow");
            Assert.AreEqual(2, removed);
            Assert.AreEqual(1, shop.Count);
        }

        [TestMethod]
        public void RemoveAt_InvalidIndex_ReturnsFalse()
        {
            shop.Add(sword);
            Assert.IsFalse(shop.RemoveAt(5));
            Assert.IsTrue(shop.RemoveAt(0));
            Assert.AreEqual(0, shop.Count);
        }

        [TestMethod]
        public void Clear_EmptiesCollection()
        {
            shop.Add(sword);
            shop.Add(shield);
            shop.Clear();
            Assert.AreEqual(0, shop.Count);
        }
    }
}
