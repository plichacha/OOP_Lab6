# OOP Lab 6 — Generics. Collections

Практична робота Lab-6 з об'єктно-орієнтованого програмування.
Тема: **узагальнені типи й колекції** — зберігання об'єктів класу `VirtualItem`
в узагальненій колекції `List<T>` із додаванням, видаленням і пошуком через методи колекції.

## Склад рішення
- `OOP_Lab6_Nesteruk/` — основний проєкт
  - `VirtualItem.cs` — клас предметної області (з попередніх робіт)
  - `ItemRarity.cs` — перелік (`enum`) рідкості предмета
  - `ItemCollection.cs` — узагальнена колекція на базі `List<VirtualItem>`
  - `Program.cs` — консольне меню демонстрації
- `OOP_Lab6_Nesteruk.Tests/` — проєкт модульних тестів MSTest
  - `ItemCollectionTests.cs` — тести колекції
  - `VirtualItemTests.cs` — тести базового класу (з Lab-5)
- `OOP_Lab6_Nesteruk.sln` — рішення Visual Studio

## Клас колекції `ItemCollection`
Інкапсулює `List<VirtualItem>` і надає бізнес-методи, незалежні від вводу/виводу:
`Add`, `Remove`, `RemoveAt`, `RemoveByName` (через `List.RemoveAll`),
`FindByName` (`List.Find`), `FindAllByRarity` (`List.FindAll`), `Contains`,
`IndexOf`, `Clear`, індексатор `this[int]` і властивість `Items : IReadOnlyList<VirtualItem>`.

## Тестування
Усього 32 модульні тести (MSTest): 9 для колекції `ItemCollection` + 23 для `VirtualItem`.
```
dotnet test
```

## Запуск
Visual Studio: відкрити `OOP_Lab6_Nesteruk.sln` → F5.
Термінал (потрібен .NET SDK 8):
```
dotnet run --project OOP_Lab6_Nesteruk
```

## Автор
Нестерук Ірина — Національний аерокосмічний університет «ХАІ», гр. 621-п, варіант 15
