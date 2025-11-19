using System;

class Program
{
    static void Main()
    {
        Console.Title = "Автосалон — Консольна система";
        ShowMainMenu();
    }


    static void ShowMainMenu()
    {
        Console.WriteLine("\n===== АВТОСАЛОН — ГОЛОВНЕ МЕНЮ =====");
        Console.WriteLine("1. Перегляд автомобiлiв");
        Console.WriteLine("2. Пошук авто");
        Console.WriteLine("3. Розрахунок вартостi покупки");
        Console.WriteLine("4. Iнформацiя про автосалон");
        Console.WriteLine("5. Налаштування");
        Console.WriteLine("0. Вихiд");
        Console.Write("Ваш вибiр: ");

        int choice = ReadInt();

        switch (choice)
        {
            case 1: ShowCarsMenu(); break;
            case 2: ShowSearchMenu(); break;
            case 3: ShowPriceMenu(); break;
            case 4: ShowInfoMenu(); break;
            case 5: ShowSettingsMenu(); break;
            case 0:
                Console.WriteLine("Вихiд з програми...");
                return;

            default:
                Console.WriteLine("Неправильний вибiр!");
                break;
        }

        ShowMainMenu();
    }


    static void ShowCarsMenu()
    {
        Console.WriteLine("\n--- ПЕРЕГЛЯД АВТОМОБIЛIВ ---");
        Console.WriteLine("1. Усi авто");
        Console.WriteLine("2. Легковi");
        Console.WriteLine("3. Позашляховики");
        Console.WriteLine("4. Електромобiлi");
        Console.WriteLine("5. Назад");
        Console.Write("Ваш вибiр: ");

        int choice = ReadInt();

        switch (choice)
        {
            case 1: ShowAllCars(); break;
            case 2: Console.WriteLine("Легковi авто: функцiя в розробцi."); break;
            case 3: Console.WriteLine("Позашляховики: функцiя в розробцi."); break;
            case 4: Console.WriteLine("Електромобiлi: функцiя в розробцi."); break;
            case 5: return;
            default: Console.WriteLine("Помилка вибору!"); break;
        }

        ShowCarsMenu();
    }

    static void ShowAllCars()
    {
        Console.WriteLine("\nСписок доступних авто:");
        ShowCar("Toyota Camry", 2019, 25000);
        ShowCar("BMW X5", 2021, 58000);
        ShowCar("Tesla Model 3", 2022, 39000);
    }

    static void ShowCar(string name)
    {
        Console.WriteLine($"Авто: {name}");
    }

    static void ShowCar(string name, int year, double price)
    {
        Console.WriteLine($"Авто: {name}, Рiк: {year}, Цiна: {price}$");
    }


    static void ShowSearchMenu()
    {
        Console.WriteLine("\n--- ПОШУК АВТО ---");
        Console.WriteLine("1. За маркою");
        Console.WriteLine("2. За роком випуску");
        Console.WriteLine("3. За цiною");
        Console.WriteLine("4. За типом двигуна");
        Console.WriteLine("5. Назад");
        Console.Write("Ваш вибiр: ");

        int choice = ReadInt();

        switch (choice)
        {
            case 1:
                Console.Write("Введiть марку: ");
                string brand = Console.ReadLine();
                Console.WriteLine($"Пошук за маркою '{brand}': функцiя в розробцi.");
                break;

            case 2:
                Console.Write("Рiк: ");
                int year = ReadInt();
                Console.WriteLine($"Пошук авто {year} року: функцiя в розробцi.");
                break;

            case 3:
                Console.Write("Максимальна цiна: ");
                double maxPrice = ReadDouble();
                Console.WriteLine($"Пошук авто до {maxPrice}$: функцiя в розробцi.");
                break;

            case 4:
                Console.Write("Тип двигуна (бензин/дизель/електро): ");
                string type = Console.ReadLine();
                Console.WriteLine($"Пошук '{type}' авто: функцiя в розробцi.");
                break;

            case 5: return;

            default: Console.WriteLine("Помилка вибору!"); break;
        }

        ShowSearchMenu();
    }


    static void ShowPriceMenu()
    {
        Console.WriteLine("\n--- РОЗРАХУНОК ВАРТОСТI ПОКУПКИ ---");

        double basePrice = 0;
        double taxPercent = 0;
        double finalPrice;

        Console.Write("Введiть базову цiну авто: ");
        basePrice = ReadDouble();

        Console.Write("Податок (%): ");
        taxPercent = ReadDouble();

        // Використання ref
        AddTax(ref basePrice, taxPercent);

        // Використання out
        CalculateInsurance(basePrice, out finalPrice);

        Console.WriteLine($"\nКiнцева сума покупки: {finalPrice}$");

        Console.WriteLine("\nНатиснiть Enter...");
        Console.ReadLine();
    }

    static void AddTax(ref double price, double percent)
    {
        price += price * percent / 100.0;
    }

    static void CalculateInsurance(double price, out double result)
    {
        result = price + 500;
    }


    static void ShowInfoMenu()
    {
        Console.WriteLine("\n--- IНФОРМАЦIЯ ПРО АВТОСАЛОН ---");
        Console.WriteLine("1. Iсторiя компанiї");
        Console.WriteLine("2. Контакти");
        Console.WriteLine("3. Графiк роботи");
        Console.WriteLine("4. Назад");
        Console.Write("Ваш вибiр: ");

        int choice = ReadInt();

        switch (choice)
        {
            case 1:
                Console.WriteLine("Наш автосалон працює з 2005 року та продає новi й вживанi авто.");
                break;
            case 2:
                Console.WriteLine("Телефон: +380-00-000-00-00, Email: autosalon@gmail.com");
                break;
            case 3:
                Console.WriteLine("Графiк: Пн-Сб 09:00–19:00");
                break;
            case 4: return;
            default: Console.WriteLine("Помилка вибору!"); break;
        }

        ShowInfoMenu();
    }


    static void ShowSettingsMenu()
    {
        Console.WriteLine("\n--- НАЛАШТУВАННЯ ---");
        Console.WriteLine("1. Змiнити колiр тексту");
        Console.WriteLine("2. Очистити консоль");
        Console.WriteLine("3. Скинути налаштування");
        Console.WriteLine("4. Назад");
        Console.Write("Ваш вибiр: ");

        int choice = ReadInt();

        switch (choice)
        {
            case 1:
                ChangeColourMenu();
                break;

            case 2:
                Console.Clear();
                break;

            case 3:
                Console.ResetColor();
                Console.WriteLine("Налаштування скинуто.");
                break;

            case 4: return;

            default:
                Console.WriteLine("Помилка вибору!");
                break;
        }

        ShowSettingsMenu();
    }

    static void ChangeColourMenu()
    {
        Console.WriteLine("\nОберiть колiр:");
        Console.WriteLine("1. Зелений");
        Console.WriteLine("2. Синiй");
        Console.WriteLine("3. Жовтий");
        Console.WriteLine("4. Бiлий");
        Console.Write("Вибiр: ");

        int c = ReadInt();

        switch (c)
        {
            case 1: Console.ForegroundColor = ConsoleColor.Green; break;
            case 2: Console.ForegroundColor = ConsoleColor.Blue; break;
            case 3: Console.ForegroundColor = ConsoleColor.Yellow; break;
            case 4: Console.ForegroundColor = ConsoleColor.White; break;
            default: Console.WriteLine("Невірний колір!"); break;
        }
    }


    static int ReadInt()
    {
        try
        {
            return Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("Помилка! Введiть число.");
            return ReadInt();
        }
    }

    static double ReadDouble()
    {
        try
        {
            return double.Parse(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("Помилка! Введiть число.");
            return ReadDouble();
        }
    }
}
