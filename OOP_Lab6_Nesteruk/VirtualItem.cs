using System;
using System.Globalization;

namespace VirtualItemShop
{
    public class VirtualItem
    {
        private string name;
        private ItemRarity rarity = ItemRarity.COMMON;
        private double price;
        private int durability;

        // --- Static members (Lab-4) ---

        // Static private field: counter of correctly created objects of the domain.
        private static int createdCount = 0;

        // Static public property for the object counter (read-only from outside).
        public static int CreatedCount
        {
            get => createdCount;
            private set => createdCount = value;
        }

        // Static private field: domain characteristic common to all items of the shop
        // (name of the in-game currency the whole shop operates in).
        private static string currency = "gold";

        // Static public property for the domain characteristic (with validation).
        public static string Currency
        {
            get => currency;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Error: currency name can't be null or empty!");
                currency = value.Trim();
            }
        }

        // Separator used by ToString / Parse / TryParse.
        private const char Separator = ';';

        public bool IsTradable { get; set; } = false;
        public DateTime CreatedDate { get; private set; }
        public int UsesCount { get; private set; }

        // Заповнення полів випадковими коректними значеннями.
        // НЕ змінює лічильник — лічильник інкрементується лише в конструкторах
        // після успішної повної ініціалізації об'єкта.
        private void InitializeRandom()
        {
            Random rnd = new Random();
            string[] names = { "Sword", "Shield", "Bow", "Staff", "Amulet", "Ring" };

            Name = names[rnd.Next(names.Length)];
            Rarity = (ItemRarity)rnd.Next(Enum.GetValues(typeof(ItemRarity)).Length);
            Price = Math.Round(rnd.NextDouble() * 1000, 2);
            Durability = rnd.Next(0, 101);
            IsTradable = rnd.Next(2) == 1;
            CreatedDate = DateTime.Now;
        }

        public VirtualItem()
        {
            InitializeRandom();
            createdCount++;   // лічильник збільшується лише після успішної ініціалізації
        }

        public VirtualItem(string name, double price)
        {
            InitializeRandom();
            Name = name;      // якщо set кине виняток, createdCount++ не виконається
            Price = price;
            createdCount++;
        }

        public VirtualItem(string name, ItemRarity rarity, double price, int durability)
        {
            InitializeRandom();
            Name = name;
            Price = price;
            Rarity = rarity;
            Durability = durability;
            createdCount++;
        }

        public VirtualItem(string name, ItemRarity rarity, double price, int durability, bool isTradable)
        {
            InitializeRandom();
            Name = name;
            Price = price;
            Rarity = rarity;
            Durability = durability;
            IsTradable = isTradable;
            createdCount++;
        }

        // Зменшення лічильника при видаленні об'єкта з предметної області
        // (лічильник відображає кількість наявних коректно створених об'єктів).
        public static void OnObjectRemoved()
        {
            if (createdCount > 0) createdCount--;
        }

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Error: item name can't be null or empty!");
                if (value.Length < 3 || value.Length > 20)
                    throw new ArgumentException("Error: item name length must be between 3 and 20 characters!");
                foreach (char c in value)
                    if (!char.IsLetter(c))
                        throw new ArgumentException("Error: item name can only contain letters!");
                name = value;
            }
        }

        public ItemRarity Rarity
        {
            get => rarity;
            set
            {
                if (!Enum.IsDefined(typeof(ItemRarity), value))
                    throw new ArgumentException("Error: item rarity value isn't correct!");
                rarity = value;
            }
        }

        public double Price
        {
            get => price;
            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0 || value > int.MaxValue)
                    throw new ArgumentOutOfRangeException(nameof(value),
                        $"Error: price must be a finite number in range [0..{int.MaxValue}]!");
                price = value;
            }
        }

        public int Durability
        {
            get => durability;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentOutOfRangeException(nameof(value), "Error: durability must be in range [0..100]!");
                durability = value;
            }
        }

        public string Summary => $"{Name} ({Rarity}) - {Price:F2} {Currency}, durability {Durability}%, tradable: {(IsTradable ? "yes" : "no")}";

        public double SellPrice => ComputeSellPrice();

        // --- Non-static behavior ---

        public bool Use()
        {
            if (!CanUse()) return false;
            ApplyUsage();
            return true;
        }

        public int Use(int times)
        {
            int used = 0;
            for (int i = 0; i < times; i++)
            {
                if (!Use()) break;
                used++;
            }
            return used;
        }

        public bool Repair()
        {
            return Repair(100 - durability);
        }

        public bool Repair(int amount)
        {
            if (!CanRepair(amount)) return false;
            ApplyRepair(amount);
            return true;
        }

        public bool Enchant()
        {
            return Enchant(1);
        }

        public bool Enchant(int levels)
        {
            if (levels <= 0 || IsMaxRarity()) return false;
            for (int i = 0; i < levels && !IsMaxRarity(); i++)
                rarity++;
            return true;
        }

        // --- Static methods (Lab-4) ---

        // Domain-relevant static method: returns the more valuable of two items
        // (by real sell price). Demonstrates a static method operating on the class.
        public static VirtualItem MoreValuable(VirtualItem a, VirtualItem b)
        {
            if (a == null) throw new ArgumentNullException(nameof(a), "Error: first item is null!");
            if (b == null) throw new ArgumentNullException(nameof(b), "Error: second item is null!");
            return a.SellPrice >= b.SellPrice ? a : b;
        }

        // Converts a string into a VirtualItem object. On any error throws an
        // informative exception. Expected format (see ToString):
        // Name;Rarity;Price;Durability;IsTradable
        public static VirtualItem Parse(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                throw new ArgumentException("Error: input string is empty!");

            string[] parts = s.Split(Separator);
            if (parts.Length != 5)
                throw new FormatException("Error: string must contain 5 values separated by ';' (Name;Rarity;Price;Durability;IsTradable)!");

            string itemName = parts[0].Trim();

            if (!Enum.TryParse(parts[1].Trim(), true, out ItemRarity itemRarity) ||
                !Enum.IsDefined(typeof(ItemRarity), itemRarity))
                throw new FormatException($"Error: '{parts[1].Trim()}' is not a valid rarity (Common/Uncommon/Rare/Epic/Legendary/Mythic)!");

            if (!double.TryParse(parts[2].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out double itemPrice))
                throw new FormatException($"Error: '{parts[2].Trim()}' is not a valid price!");

            if (!int.TryParse(parts[3].Trim(), out int itemDurability))
                throw new FormatException($"Error: '{parts[3].Trim()}' is not a valid durability!");

            string tradableRaw = parts[4].Trim().ToLower();
            bool itemTradable;
            if (tradableRaw == "yes" || tradableRaw == "true") itemTradable = true;
            else if (tradableRaw == "no" || tradableRaw == "false") itemTradable = false;
            else throw new FormatException($"Error: '{parts[4].Trim()}' is not a valid tradable value (yes/no)!");

            // Property setters perform the remaining range/format validation and
            // throw informative exceptions on bad data.
            return new VirtualItem(itemName, itemRarity, itemPrice, itemDurability, itemTradable);
        }

        // Tries to convert a string into a VirtualItem. Returns true on success.
        // Calls Parse internally and never throws.
        public static bool TryParse(string s, out VirtualItem item)
        {
            try
            {
                item = Parse(s);
                return true;
            }
            catch
            {
                item = null;
                return false;
            }
        }

        // String format supported by Parse and TryParse.
        public override string ToString()
        {
            return string.Join(Separator.ToString(),
                Name,
                Rarity,
                Price.ToString("F2", CultureInfo.InvariantCulture),
                Durability,
                IsTradable ? "yes" : "no");
        }

        // --- Private helpers ---

        private bool CanUse()
        {
            return durability >= 10;
        }

        private void ApplyUsage()
        {
            durability -= 10;
            UsesCount++;
        }

        private bool CanRepair(int amount)
        {
            return durability < 100 && amount > 0;
        }

        private void ApplyRepair(int amount)
        {
            durability += amount;
            if (durability > 100) durability = 100;
        }

        private bool IsMaxRarity()
        {
            return rarity == ItemRarity.MYTHIC;
        }

        private double ComputeSellPrice()
        {
            double rarityMultiplier = 1 + (int)rarity * 0.5;
            double durabilityFactor = durability / 100.0;
            return Math.Round(price * rarityMultiplier * durabilityFactor, 2);
        }
    }
}
