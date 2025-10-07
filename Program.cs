using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VendingApp
{

    abstract class Item
    {
        public string Name { get; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        protected Item(string name, decimal price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public override string ToString() => $"{Name} - {Price} руб. (Остаток: {Quantity})";
    }

    class Product : Item
    {
        public Product(string name, decimal price, int quantity)
            : base(name, price, quantity) { }
    }

    interface IMoneyHandler
    {
        void InsertMoney(decimal amount);
        void Cancel();
        decimal GetInsertedMoney();
        void GiveChange();
    }

    class Inventory<T> where T : Item
    {
        private readonly List<T> items = new();

        public IReadOnlyList<T> Items => items.AsReadOnly();

        public void Add(T item) => items.Add(item);

        public T GetByIndex(int index)
        {
            if (index < 0 || index >= items.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Неверный индекс товара");
            return items[index];
        }

        public void ShowAll()
        {
            for (int i = 0; i < items.Count; i++)
                Console.WriteLine($"{i + 1}. {items[i]}");
        }
    }

    class VendingMachine : IMoneyHandler
    {
        private readonly Inventory<Product> inventory = new();
        private decimal insertedMoney;
        private decimal collectedMoney;

        public VendingMachine()
        {
            inventory.Add(new Product("Вода", 50, 5));
            inventory.Add(new Product("Сок", 70, 3));
            inventory.Add(new Product("Шоколад", 90, 2));
        }

        public async Task BuyProductAsync(int index)
        {
            try
            {
                Product product = inventory.GetByIndex(index - 1);

                if (product.Quantity <= 0)
                {
                    Console.WriteLine("Товар закончился.");
                    return;
                }

                if (insertedMoney < product.Price)
                {
                    Console.WriteLine("Недостаточно средств.");
                    return;
                }

                Console.WriteLine($"Покупка товара {product.Name}...");
                await Task.Delay(1000);

                insertedMoney -= product.Price;
                collectedMoney += product.Price;
                product.Quantity--;

                Console.WriteLine($"Вы получили {product.Name}.");
                GiveChange();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        public void InsertMoney(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Некорректная сумма.");
                return;
            }

            insertedMoney += amount;
            Console.WriteLine($"Внесено: {insertedMoney} руб.");
        }

        public void Cancel()
        {
            Console.WriteLine($"Возврат {insertedMoney} руб.");
            insertedMoney = 0;
        }

        public void GiveChange()
        {
            if (insertedMoney > 0)
            {
                Console.WriteLine($"Ваша сдача: {insertedMoney} руб.");
                insertedMoney = 0;
            }
        }

        public decimal GetInsertedMoney() => insertedMoney;

        public void ShowProducts() => inventory.ShowAll();

        public void AdminMenu()
        {
            Console.Write("Введите пароль администратора: ");
            string password = Console.ReadLine();

            if (password != "1234")
            {
                Console.WriteLine("Неверный пароль.");
                return;
            }

            while (true)
            {
                Console.WriteLine("\n--- Админ меню ---");
                Console.WriteLine("1. Добавить товар");
                Console.WriteLine("2. Пополнить товар");
                Console.WriteLine("3. Посмотреть собранные деньги");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Название товара: ");
                        string name = Console.ReadLine();
                        Console.Write("Цена: ");
                        decimal price = decimal.Parse(Console.ReadLine());
                        Console.Write("Количество: ");
                        int qty = int.Parse(Console.ReadLine());
                        inventory.Add(new Product(name, price, qty));
                        break;

                    case "2":
                        inventory.ShowAll();
                        Console.Write("Выберите товар: ");
                        int index = int.Parse(Console.ReadLine());
                        Console.Write("Добавить количество: ");
                        int addQty = int.Parse(Console.ReadLine());
                        inventory.GetByIndex(index - 1).Quantity += addQty;
                        break;

                    case "3":
                        Console.WriteLine($"Собранные деньги: {collectedMoney} руб.");
                        collectedMoney = 0;
                        break;

                    case "4":
                        return;
                }
            }
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            VendingMachine machine = new();

            while (true)
            {
                Console.WriteLine("\n--- Вендинговый автомат ---");
                Console.WriteLine("1. Показать товары");
                Console.WriteLine("2. Внести деньги");
                Console.WriteLine("3. Купить товар");
                Console.WriteLine("4. Отмена и возврат монет");
                Console.WriteLine("5. Админ режим");
                Console.WriteLine("6. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        machine.ShowProducts();
                        break;

                    case "2":
                        Console.Write("Введите сумму: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                            machine.InsertMoney(amount);
                        else
                            Console.WriteLine("Ошибка ввода.");
                        break;

                    case "3":
                        machine.ShowProducts();
                        Console.Write("Выберите товар: ");
                        if (int.TryParse(Console.ReadLine(), out int index))
                            await machine.BuyProductAsync(index);
                        else
                            Console.WriteLine("Ошибка ввода.");
                        break;

                    case "4":
                        machine.Cancel();
                        break;

                    case "5":
                        machine.AdminMenu();
                        break;

                    case "6":
                        return;

                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        }
    }
}
