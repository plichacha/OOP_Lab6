using System;
using System.Collections.Generic;

namespace VirtualItemShop
{
    /// <summary>
    /// Lab-6: колекція об'єктів предметної області на базі узагальненої
    /// колекції List&lt;T&gt;. Додавання, видалення та пошук об'єктів виконуються
    /// через відповідні методи колекції List&lt;VirtualItem&gt;.
    /// Методи цього класу не залежать від введення/виведення (без Console).
    /// </summary>
    public class ItemCollection
    {
        private readonly List<VirtualItem> items = new List<VirtualItem>();

        public int Count => items.Count;

        // Додавання об'єкта (метод List<T>.Add)
        public void Add(VirtualItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item), "Error: item is null!");
            items.Add(item);
        }

        // Видалення конкретного об'єкта (метод List<T>.Remove)
        public bool Remove(VirtualItem item)
        {
            bool removed = items.Remove(item);
            if (removed) VirtualItem.OnObjectRemoved();
            return removed;
        }

        // Видалення за індексом (метод List<T>.RemoveAt)
        public bool RemoveAt(int index)
        {
            if (index < 0 || index >= items.Count) return false;
            items.RemoveAt(index);
            VirtualItem.OnObjectRemoved();
            return true;
        }

        // Видалення всіх об'єктів із заданою назвою (метод List<T>.RemoveAll)
        public int RemoveByName(string name)
        {
            int removed = items.RemoveAll(it => string.Equals(it.Name, name, StringComparison.OrdinalIgnoreCase));
            for (int i = 0; i < removed; i++) VirtualItem.OnObjectRemoved();
            return removed;
        }

        // Пошук першого об'єкта за назвою (метод List<T>.Find)
        public VirtualItem FindByName(string name)
        {
            return items.Find(it => string.Equals(it.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        // Пошук усіх об'єктів заданої рідкісності (метод List<T>.FindAll)
        public List<VirtualItem> FindAllByRarity(ItemRarity rarity)
        {
            return items.FindAll(it => it.Rarity == rarity);
        }

        // Перевірка наявності об'єкта (метод List<T>.Contains)
        public bool Contains(VirtualItem item) => items.Contains(item);

        // Індекс об'єкта (метод List<T>.IndexOf)
        public int IndexOf(VirtualItem item) => items.IndexOf(item);

        // Очищення колекції (метод List<T>.Clear)
        public void Clear()
        {
            int n = items.Count;
            items.Clear();
            for (int i = 0; i < n; i++) VirtualItem.OnObjectRemoved();
        }

        // Доступ лише для читання до елементів (для виведення у Program)
        public IReadOnlyList<VirtualItem> Items => items;

        public VirtualItem this[int index] => items[index];
    }
}
