using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8._2
{
    abstract class Product
    {
        protected string name;
        protected double price;
        protected int age;

        public Product(string name, double price, int age)
        {
            this.name = name;
            this.price = price;
            this.age = age;
        }

        public int GetAge()
        {
            return age;
        }

        public abstract void ShowInfo();
    }

    class Toy : Product
    {
        private string manufacturer;
        private string material;

        public Toy(string name,
                   double price,
                   string manufacturer,
                   string material,
                   int age)
            : base(name, price, age)
        {
            this.manufacturer = manufacturer;
            this.material = material;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("\nИгрушка");
            Console.WriteLine($"Название: {name}");
            Console.WriteLine($"Цена: {price}");
            Console.WriteLine($"Производитель: {manufacturer}");
            Console.WriteLine($"Материал: {material}");
            Console.WriteLine($"Возраст: {age}+");
        }
    }
    class Book : Product
    {
        private string author;
        private string publisher;

        public Book(string name,
                    string author,
                    double price,
                    string publisher,
                    int age)
            : base(name, price, age)
        {
            this.author = author;
            this.publisher = publisher;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("\nКнига");
            Console.WriteLine($"Название: {name}");
            Console.WriteLine($"Автор: {author}");
            Console.WriteLine($"Цена: {price}");
            Console.WriteLine($"Издательство: {publisher}");
            Console.WriteLine($"Возраст: {age}+");
        }
    }

    class SportInventory : Product
    {
        private string manufacturer;

        public SportInventory(string name,
                              double price,
                              string manufacturer,
                              int age)
            : base(name, price, age)
        {
            this.manufacturer = manufacturer;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("\nСпорт-инвентарь");
            Console.WriteLine($"Название: {name}");
            Console.WriteLine($"Цена: {price}");
            Console.WriteLine($"Производитель: {manufacturer}");
            Console.WriteLine($"Возраст: {age}+");
        }
    }
    class Program
    {
        static void Main()
        {
            List<Product> products = new List<Product>();

            products.Add(
                new Toy("Машинка", 250,
                "Hot Wheels", "Пластик", 3));

            products.Add(
                new Book("Гарри Поттер",
                "Роулинг", 500,
                "Росмэн", 12));

            products.Add(
                new SportInventory(
                "Футбольный мяч",
                1200,
                "Adidas",
                10));

            Console.WriteLine("Каталог товаров:");

            foreach (Product p in products)
            {
                p.ShowInfo();
            }

            Console.Write("\nВведите возраст: ");
            int requiredAge = int.Parse(Console.ReadLine());

            Console.WriteLine("\nПодходящие товары:");

            foreach (Product p in products)
            {
                if (p.GetAge() <= requiredAge)
                {
                    p.ShowInfo();
                }
            }
            Console.ReadLine();
        }
    }
}
