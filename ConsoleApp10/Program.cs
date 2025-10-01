using System;

namespace ShopApp
{
    struct Product
    {
        public string Name;
        public decimal Price;
        public double Proteins;
        public double Fats;
        public double Carbs;

        public Product(string name, decimal price, double proteins, double fats, double carbs)
        {
            Name = name;
            Price = price;
            Proteins = proteins;
            Fats = fats;
            Carbs = carbs;
        }

        public override string ToString()
        {
            return $"{Name} - {Price} грн (Б:{Proteins}г, Ж:{Fats}г, В:{Carbs}г)";
        }
    }

    class Cart
    {
        private Product[] products = new Product[100];
        private int count = 0;

        public void AddProduct(Product p)
        {
            if (count < products.Length)
            {
                products[count] = p;
                count++;
            }
        }

        public decimal GetTotalPrice()
        {
            decimal sum = 0;
            for (int i = 0; i < count; i++)
                sum += products[i].Price;
            return sum;
        }

        public double GetTotalProteins()
        {
            double sum = 0;
            for (int i = 0; i < count; i++)
                sum += products[i].Proteins;
            return sum;
        }

        public double GetTotalFats()
        {
            double sum = 0;
            for (int i = 0; i < count; i++)
                sum += products[i].Fats;
            return sum;
        }

        public double GetTotalCarbs()
        {
            double sum = 0;
            for (int i = 0; i < count; i++)
                sum += products[i].Carbs;
            return sum;
        }

        public void PrintReceipt()
        {
            Console.WriteLine("\nВаш чек");
            for (int i = 0; i < count; i++)
                Console.WriteLine(products[i]);

            Console.WriteLine($"\nЗагальна ціна {GetTotalPrice()} грн");
            Console.WriteLine($"Разом Б {GetTotalProteins()} г, Ж {GetTotalFats()} г, В {GetTotalCarbs()} г");
            Console.WriteLine($"Дата покупки {DateTime.Now}");

            if (GetTotalProteins() > 150)
                Console.WriteLine(" Забагато білків на день!");
            if (GetTotalFats() > 100)
                Console.WriteLine("Забагато жирів на день!");
            if (GetTotalCarbs() > 250)
                Console.WriteLine(" Забагато вуглеводів на день!");
        }
    }

    class Program
    {
        static void Main()
        {
            Product apple = new Product("Яблуко", 15, 0.3, 0.2, 14);
            Product bread = new Product("Хліб", 25, 8, 2, 50);
            Product chicken = new Product("Курка", 120, 25, 5, 0);
            Product cheese = new Product("Сир", 90, 20, 30, 2);
            Product chocolate = new Product("Шоколад", 50, 4, 20, 60);

            Cart cart = new Cart();

            while (true)
            {
                Console.WriteLine("\nМеню магазину:");
                Console.WriteLine("1. Яблуко");
                Console.WriteLine("2. Хліб");
                Console.WriteLine("3. Курка");
                Console.WriteLine("4. Сир");
                Console.WriteLine("5. Шоколад");
                Console.WriteLine("0. Завершити покупку");

                Console.Write("Оберіть продукт ");
                string choice = Console.ReadLine();

                if (choice == "1") cart.AddProduct(apple);
                else if (choice == "2") cart.AddProduct(bread);
                else if (choice == "3") cart.AddProduct(chicken);
                else if (choice == "4") cart.AddProduct(cheese);
                else if (choice == "5") cart.AddProduct(chocolate);
                else if (choice == "0")
                {
                    cart.PrintReceipt();
                    break;
                }
                else Console.WriteLine("Невірний вибір!");
            }
        }
    }
}
