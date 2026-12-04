using System;

namespace LW1
{
    class Person
    {
        public string name = "Ben";
        public int age = 18;
        public string email = "ben@gmail.com";

        public Person(string name)
        {
            this.name = name;
        }

        public Person(string name, int age) : this(name)
        {
            this.age = age;
        }

        public Person(string name, int age, string email)
            : this("Bob", age) 
        {
            this.email = email;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== BY ТОТ САМЫЙ БЕЗДАРЬ ===");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("=== РЕГИСТРАЦИЯ ===");

            Console.Write("Введите имя: ");
            string name = Console.ReadLine();

            Console.Write("Введите возраст: ");
            string ageInput = Console.ReadLine();

            Console.Write("Введите Email: ");
            string email = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine("=== ПРОВЕРКА ===");


            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Ошибка: имя не может быть пустым.");
                return;
            }

            name = name.Trim();
            name = name.Substring(0, 1).ToUpper()
                 + name.Substring(1).ToLower();

            if (!int.TryParse(ageInput, out int age))
            {
                Console.WriteLine("Ошибка: возраст должен быть числом.");
                return;
            }

            if (!CheckData(email))
            {
                Console.WriteLine("Ошибка: неверный формат Email.");
                return;
            }

            Console.WriteLine("Данные введены корректно.");

            Person user = new Person(name, age, email);

            Console.WriteLine();
            Console.WriteLine("=== СОХРАНЕННЫЕ ДАННЫЕ ===");

            Console.WriteLine($"Имя: {user.name}");
            Console.WriteLine($"Возраст: {user.age}");
            Console.WriteLine($"Email: {user.email}");

            Console.WriteLine();
            Console.WriteLine("=== ПРОВЕРКА СОХРАНЕНИЯ ===");

            if (name != user.name)
            {
                Console.WriteLine("Ошибка!");
                Console.WriteLine($"Было введено имя: {name}");
                Console.WriteLine($"Было сохранено имя: {user.name}");
            }
        }

        static bool CheckData(string email)
        {
            int at = email.IndexOf('@');
            int dot = email.LastIndexOf('.');

            return at > 0 &&
                   dot > at + 1 &&
                   dot < email.Length - 1 &&
                   at == email.LastIndexOf('@');
        }
    }
}

