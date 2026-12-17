using System;
using System.Collections.Generic;
using System.Globalization;

namespace TrpoLab
{
    // Базовый класс «Персона»
    class Person
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }

        // Конструктор: записывает фамилию, имя и отчество
        public Person(string lastName, string firstName,
            string middleName)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }

        // Возвращает ФИО одной строкой
        public string GetFIO()
        {
            return LastName + " " + FirstName + " " + MiddleName;
        }
    }

    // Заказчик – наследник класса Person
    class Customer : Person
    {
        public string Phone { get; set; }
        public bool IsRegular { get; set; }
        public double Discount { get; set; }

        public Customer(string lastName = "", string firstName = "",
            string middleName = "", string phone = "")
            : base(lastName, firstName, middleName)
        {
            Phone = phone;
            IsRegular = false;
            Discount = 0;
        }

        // Выбор тура: создаёт заказ на выбранный тур
        public Order SelectTour(Tour tour)
        {
            return new Order(this, tour);
        }

        // Оплата заказа выбранным способом
        public bool PayOrder(Order order, string method)
        {
            // оплатить можно только подтверждённый заказ
            if (!order.IsConfirmed || order.Payment != null)
            {
                return false;
            }
            try
            {
                Payment payment = new Payment(order.TotalCost, method);
                bool result = payment.Pay();
                if (result)
                {
                    order.Payment = payment;
                }
                return result;
            }
            catch (ArgumentException)
            {
                // сумма заказа оказалась некорректной
                return false;
            }
        }
    }

    // Турагент – наследник класса Person
    class TravelAgent : Person
    {
        public string Position { get; set; }
        public TourCatalog Catalog { get; set; }

        public TravelAgent(string lastName = "", string firstName = "",
            string middleName = "", string position = "",
            TourCatalog catalog = null)
            : base(lastName, firstName, middleName)
        {
            Position = position;
            Catalog = catalog;
        }

        // Добавляет тур в каталог
        public void AddTour(Tour tour)
        {
            Catalog.Add(tour);
        }

        // Определяет тур как «горящий» (или снимает отметку)
        public void MarkAsHot(Tour tour, bool isHot)
        {
            tour.IsHot = isHot;
        }

        // Устанавливает скидку клиенту, %
        public void SetDiscount(Customer customer, double percent)
        {
            customer.Discount = percent;
            customer.IsRegular = percent > 0;
        }

        // Подтверждает бронирование
        public void ConfirmBooking(Order order)
        {
            order.Confirm();
        }
    }

    // Заказ на тур
    class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalCost { get; set; }
        public bool IsConfirmed { get; set; }
        public Customer Customer { get; set; }
        public Tour Tour { get; set; }
        public Payment Payment { get; set; }

        public Order(Customer customer = null, Tour tour = null,
            int id = 0)
        {
            Id = id;
            OrderDate = DateTime.Now;
            Customer = customer;
            Tour = tour;
            IsConfirmed = false;
            if (Customer != null && Tour != null)
            {
                TotalCost = CalculateCost();
            }
        }

        // Расчёт стоимости с учётом скидки постоянного клиента
        public double CalculateCost()
        {
            double cost = Tour.GetPrice();
            if (Customer.IsRegular)
            {
                cost = cost - cost * Customer.Discount / 100;
            }
            return cost;
        }

        // Подтверждение заказа
        public void Confirm()
        {
            TotalCost = CalculateCost();
            IsConfirmed = true;
        }
    }

    // Оплата заказа
    class Payment
    {
        // Константы: допустимые способы оплаты
        public const string Cash = "Наличный";
        public const string Card = "Безналичный";

        public double Amount { get; set; }
        public DateTime PayDate { get; set; }
        public string Method { get; set; }

        public Payment(double amount = 0, string method = "")
        {
            if (amount < 0)
            {
                throw new ArgumentException(
                    "Сумма оплаты не может быть < 0");
            }
            Amount = amount;
            Method = method;
        }

        // Выполняет оплату: запоминает дату платежа
        public bool Pay()
        {
            if (Amount > 0 && (Method == Cash || Method == Card))
            {
                PayDate = DateTime.Now;
                return true;
            }
            return false;
        }
    }

    // Базовый класс «Тур»
    class Tour
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public double Price { get; set; }
        public DateTime StartDate { get; set; }
        public int Days { get; set; }
        public bool IsHot { get; set; }

        public Tour(string name = "", string country = "",
            double price = 0, DateTime startDate = default(DateTime),
            int days = 0)
        {
            Name = name;
            Country = country;
            Price = price;
            StartDate = startDate;
            Days = days;
            IsHot = false;
        }

        // Цена тура
        public double GetPrice()
        {
            return Price;
        }

        // Описание тура
        public virtual string GetInfo()
        {
            return Name + " (" + Country + "), " +
                StartDate.ToString("dd.MM.yyyy") + ", " + Days +
                " дн., " + Price + " руб.";
        }
    }

    // Тур «Отдых»
    class RestTour : Tour
    {
        public string Hotel { get; set; }
        public string MealPlan { get; set; }

        public RestTour(string name = "", string country = "",
            double price = 0, DateTime startDate = default(DateTime),
            int days = 0, string hotel = "", string mealPlan = "")
            : base(name, country, price, startDate, days)
        {
            Hotel = hotel;
            MealPlan = mealPlan;
        }

        // Описание тура: общие данные, отель и питание
        public override string GetInfo()
        {
            return base.GetInfo() + ", отель: " + Hotel +
                ", питание: " + MealPlan;
        }
    }

    // Тур «Экскурсия»
    class ExcursionTour : Tour
    {
        public string Program { get; set; }
        public int GroupSize { get; set; }

        public ExcursionTour(string name = "", string country = "",
            double price = 0, DateTime startDate = default(DateTime),
            int days = 0, string program = "", int groupSize = 0)
            : base(name, country, price, startDate, days)
        {
            Program = program;
            GroupSize = groupSize;
        }

        // Описание тура: общие данные, программа и размер группы
        public override string GetInfo()
        {
            return base.GetInfo() + ", программа: " + Program +
                ", группа: " + GroupSize + " чел.";
        }
    }

    // Тур «Шоппинг»
    class ShoppingTour : Tour
    {
        public string Shops { get; set; }
        public int ShoppingDays { get; set; }

        public ShoppingTour(string name = "", string country = "",
            double price = 0, DateTime startDate = default(DateTime),
            int days = 0, string shops = "", int shoppingDays = 0)
            : base(name, country, price, startDate, days)
        {
            Shops = shops;
            ShoppingDays = shoppingDays;
        }

        // Описание тура: общие данные, магазины и дни шоппинга
        public override string GetInfo()
        {
            return base.GetInfo() + ", магазины: " + Shops +
                ", дней шоппинга: " + ShoppingDays;
        }
    }

    // Каталог туров
    class TourCatalog
    {
        protected List<Tour> Tours;

        public TourCatalog()
        {
            Tours = new List<Tour>();
        }

        // Добавляет тур в каталог
        public void Add(Tour tour)
        {
            Tours.Add(tour);
        }

        // Удаляет тур из каталога
        public void Remove(Tour tour)
        {
            Tours.Remove(tour);
        }

        // Очищает каталог
        public void Clear()
        {
            Tours.Clear();
        }

        // Возвращает тур по номеру (нумерация с 1)
        public Tour GetByIndex(int index)
        {
            return Tours[index - 1];
        }

        // Ищет тур по названию
        public Tour Find(string name)
        {
            foreach (Tour tour in Tours)
            {
                if (tour.Name == name)
                {
                    return tour;
                }
            }
            return null;
        }

        // Возвращает список «горящих» туров
        public List<Tour> GetHotTours()
        {
            List<Tour> hot = new List<Tour>();
            foreach (Tour tour in Tours)
            {
                if (tour.IsHot)
                {
                    hot.Add(tour);
                }
            }
            return hot;
        }

        // Количество туров в каталоге
        public int GetCount()
        {
            return Tours.Count;
        }

        // Выводит каталог туров на консоль
        public void Print()
        {
            if (Tours.Count > 0)
            {
                int index = 1;
                Console.WriteLine("Каталог туров");
                foreach (Tour tour in Tours)
                {
                    string hot = "";
                    if (tour.IsHot)
                    {
                        hot = " [ГОРЯЩИЙ]";
                    }
                    Console.WriteLine(index + ". " + tour.GetInfo() +
                        hot);
                    index++;
                }
            }
            else
            {
                Console.WriteLine("Каталог пуст!");
            }
        }
    }

    class Program
    {
        // Ввод целого числа из диапазона [min; max]
        static int ReadInt(string prompt, int min, int max)
        {
            int value = 0;
            bool correct = false;
            do
            {
                Console.Write(prompt);
                correct = int.TryParse(Console.ReadLine(), out value);
                if (!correct || value < min || value > max)
                {
                    correct = false;
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (!correct);
            return value;
        }

        // Ввод вещественного числа из диапазона [min; max]
        static double ReadDouble(string prompt, double min, double max)
        {
            double value = 0;
            bool correct = false;
            do
            {
                Console.Write(prompt);
                correct = double.TryParse(Console.ReadLine().Replace(',', '.'),
                    NumberStyles.Float, CultureInfo.InvariantCulture,
                    out value);
                if (!correct || value < min || value > max)
                {
                    correct = false;
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (!correct);
            return value;
        }

        // Ввод даты в формате дд.мм.гггг
        static DateTime ReadDate(string prompt)
        {
            DateTime value = DateTime.Now;
            bool correct = false;
            do
            {
                Console.Write(prompt);
                correct = DateTime.TryParseExact(Console.ReadLine(),
                    "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out value);
                if (!correct)
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (!correct);
            return value;
        }

        // Ввод строки с приглашением
        static string ReadText(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        // Сообщение и ожидание нажатия клавиши «Ввод»
        static void Pause(string message)
        {
            Console.Write(message +
                "\r\n\r\nНажмите \"Ввод\" для продолжения");
            Console.ReadLine();
        }

        // Вывод списка заказов
        static void PrintOrders(List<Order> orders,
            HashSet<Order> discountSet)
        {
            Console.WriteLine("Заказы");
            foreach (Order order in orders)
            {
                string status = "ожидает назначения скидки";
                if (order.Payment != null)
                {
                    status = "оплачен";
                }
                else if (order.IsConfirmed)
                {
                    status = "подтвержден";
                }
                else if (discountSet.Contains(order))
                {
                    status = "скидка назначена, ожидает подтверждения";
                }
                Console.WriteLine(order.Id + ". " +
                    order.Customer.GetFIO() + " | " +
                    order.Tour.Name + " | " + order.TotalCost +
                    " руб. | " + status);
            }
        }

        // Количество заказов заказчика
        static int CountOrders(List<Order> orders, Customer client)
        {
            int amount = 0;
            foreach (Order item in orders)
            {
                if (item.Customer == client)
                {
                    amount++;
                }
            }
            return amount;
        }

        // Статус заказчика: один заказ - новый, больше - постоянный
        // (для постоянного дополнительно выводится его скидка)
        static string GetStatus(List<Order> orders, Customer client)
        {
            if (CountOrders(orders, client) > 1)
            {
                return "постоянный, скидка " + client.Discount + "%";
            }
            return "новый";
        }

        // Вывод списка заказчиков
        static void PrintCustomers(List<Customer> customers,
            List<Order> orders)
        {
            Console.WriteLine("Заказчики");
            int number = 1;
            foreach (Customer client in customers)
            {
                Console.WriteLine(number + ". " + client.GetFIO() +
                    ", " + client.Phone + " | заказов: " +
                    CountOrders(orders, client) + " | " +
                    GetStatus(orders, client));
                number++;
            }
        }

        // Вывод заказчиков с неподтвержденными заказами и их статусом
        static void PrintPendingCustomers(List<Customer> clients,
            List<Order> pending, List<Order> orders)
        {
            Console.WriteLine("Заказчики с неподтвержденными заказами");
            int number = 1;
            foreach (Customer client in clients)
            {
                Console.WriteLine(number + ". " + client.GetFIO() +
                    " | " + GetStatus(orders, client) +
                    " | заказов: " + CountOrders(orders, client) +
                    ", ждут подтверждения: " +
                    CountOrders(pending, client));
                number++;
            }
        }

        // Отбор заказов: mode 1 - неподтвержденные,
        // mode 2 - подтвержденные, но неоплаченные
        static List<Order> FilterOrders(List<Order> orders, int mode)
        {
            List<Order> result = new List<Order>();
            foreach (Order item in orders)
            {
                if (mode == 1 && !item.IsConfirmed)
                {
                    result.Add(item);
                }
                else if (mode == 2 && item.IsConfirmed &&
                    item.Payment == null)
                {
                    result.Add(item);
                }
            }
            return result;
        }

        // Ввод номера заказа из переданного списка
        static Order ReadOrder(List<Order> list, string prompt)
        {
            Order result = null;
            do
            {
                int id = ReadInt(prompt, 1, int.MaxValue);
                foreach (Order item in list)
                {
                    if (item.Id == id)
                    {
                        result = item;
                    }
                }
                if (result == null)
                {
                    Console.WriteLine("Такого заказа нет в списке!\r\n" +
                        "Повторите ввод");
                }
            }
            while (result == null);
            return result;
        }

        static void Main(string[] args)
        {
            TravelAgent agent = null;
            Customer customer = null;
            Order order = null;
            Tour tour = null;
            List<Order> orders = new List<Order>();
            List<Customer> customers = new List<Customer>();
            // заказы, для которых турагент назначил скидку
            HashSet<Order> discountSet = new HashSet<Order>();
            byte selectItem = 0;
            string name = "";
            string country = "";
            double price = 0;
            DateTime startDate = DateTime.Now;
            int days = 0;
            int kind = 0;
            int index = 0;

            while (selectItem != 10)
            {
                Console.Clear();
                Console.WriteLine("Приложение «Турагентство»\r\n");
                switch (selectItem)
                {
                    case 0:
                        Console.WriteLine("Выберите действие:");
                        if (agent == null)
                        {
                            Console.WriteLine("1 - Создать турагента");
                        }
                        else
                        {
                            Console.WriteLine("1 - Очистить каталог");
                            Console.WriteLine("2 - Добавить тур");
                            Console.WriteLine("3 - Горящий тур");
                            Console.WriteLine("4 - Показать каталог");
                            Console.WriteLine("5 - Оформить заказ");
                            Console.WriteLine("6 - Назначить скидку");
                            Console.WriteLine("7 - Подтвердить заказ");
                            Console.WriteLine("8 - Оплатить заказ");
                            Console.WriteLine("9 - Показать заказы");
                        }
                        Console.WriteLine("10 - Выход");
                        if (!byte.TryParse(Console.ReadLine(),
                            out selectItem) || selectItem > 10 ||
                            (agent == null && selectItem > 1
                            && selectItem < 10))
                        {
                            Pause("Ошибка ввода!");
                            selectItem = 0;
                        }
                        break;
                    case 1:
                        if (agent == null)
                        {
                            string lastName = ReadText("Введите фамилию турагента: ");
                            string firstName = ReadText("Введите имя турагента: ");
                            string middleName = ReadText("Введите отчество турагента: ");
                            agent = new TravelAgent(lastName, firstName,
                                middleName, "Турагент", new TourCatalog());
                            Pause("Турагент создан!");
                        }
                        else
                        {
                            agent.Catalog.Clear();
                            orders.Clear();
                            customers.Clear();
                            discountSet.Clear();
                            Pause("Каталог, заказы и заказчики очищены!");
                        }
                        selectItem = 0;
                        break;
                    case 2:
                        name = ReadText("Введите название тура: ");
                        country = ReadText("Введите страну: ");
                        price = ReadDouble("Введите цену тура: ", 1,
                            1000000);
                        startDate = ReadDate(
                            "Введите дату начала (дд.мм.гггг): ");
                        days = ReadInt("Введите длительность (дней): ",
                            1, 365);
                        Console.WriteLine("1 - Отдых, 2 - Экскурсия, " +
                            "3 - Шоппинг");
                        kind = ReadInt("Выберите вид тура: ", 1, 3);
                        if (kind == 1)
                        {
                            string hotel = ReadText("Введите отель: ");
                            string meal = ReadText("Введите питание: ");
                            tour = new RestTour(name, country, price,
                                startDate, days, hotel, meal);
                        }
                        else if (kind == 2)
                        {
                            string program = ReadText("Введите программу: ");
                            int size = ReadInt(
                                "Введите размер группы: ", 1, 100);
                            tour = new ExcursionTour(name, country,
                                price, startDate, days, program, size);
                        }
                        else
                        {
                            string shops = ReadText("Введите магазины: ");
                            int shopDays = ReadInt(
                                "Введите дней шоппинга: ", 1, days);
                            tour = new ShoppingTour(name, country,
                                price, startDate, days, shops, shopDays);
                        }
                        agent.AddTour(tour);
                        Pause("Тур добавлен в каталог!");
                        selectItem = 0;
                        break;
                    case 3:
                        if (agent.Catalog.GetCount() > 0)
                        {
                            agent.Catalog.Print();
                            index = ReadInt("Введите номер тура: ", 1,
                                agent.Catalog.GetCount());
                            tour = agent.Catalog.GetByIndex(index);
                            agent.MarkAsHot(tour, !tour.IsHot);
                            Pause(tour.IsHot ? "Тур отмечен как горящий!" :
                                "Отметка \"горящий\" снята!");
                        }
                        else
                        {
                            Pause("Каталог пуст!");
                        }
                        selectItem = 0;
                        break;
                    case 4:
                        agent.Catalog.Print();
                        Pause("");
                        selectItem = 0;
                        break;
                    case 5:
                        if (agent.Catalog.GetCount() > 0)
                        {
                            index = 0;
                            if (customers.Count > 0)
                            {
                                PrintCustomers(customers, orders);
                                index = ReadInt("Введите номер заказчика " +
                                    "(0 - новый заказчик): ", 0,
                                    customers.Count);
                            }
                            if (index > 0)
                            {
                                customer = customers[index - 1];
                            }
                            else
                            {
                                customer = new Customer();
                                customer.LastName = ReadText("Введите фамилию заказчика: ");
                                customer.FirstName = ReadText("Введите имя заказчика: ");
                                customer.MiddleName = ReadText("Введите отчество заказчика: ");
                                customer.Phone = ReadText("Введите телефон заказчика: ");
                                customers.Add(customer);
                            }
                            agent.Catalog.Print();
                            index = ReadInt("Введите номер тура: ", 1,
                                agent.Catalog.GetCount());
                            order = customer.SelectTour(
                                agent.Catalog.GetByIndex(index));
                            order.Id = orders.Count + 1;
                            orders.Add(order);
                            Pause("Заказ № " + order.Id + " создан, " +
                                "стоимость: " + order.TotalCost +
                                " руб.");
                        }
                        else
                        {
                            Pause("Каталог пуст!");
                        }
                        selectItem = 0;
                        break;
                    case 6:
                        List<Order> pending = FilterOrders(orders, 1);
                        List<Customer> clients = new List<Customer>();
                        foreach (Order item in pending)
                        {
                            if (!clients.Contains(item.Customer))
                            {
                                clients.Add(item.Customer);
                            }
                        }
                        if (clients.Count > 0)
                        {
                            PrintPendingCustomers(clients, pending, orders);
                            index = ReadInt("Введите номер заказчика: ", 1,
                                clients.Count);
                            customer = clients[index - 1];
                            price = ReadDouble("Введите скидку клиента, " +
                                "% (сейчас " + customer.Discount +
                                ", 0 - без скидки, до 99): ", 0, 99);
                            agent.SetDiscount(customer, price);
                            // скидка действует на все неподтвержденные
                            // заказы этого заказчика
                            int affected = 0;
                            foreach (Order item in pending)
                            {
                                if (item.Customer == customer)
                                {
                                    discountSet.Add(item);
                                    affected++;
                                }
                            }
                            Pause("Скидка назначена: " +
                                customer.Discount + "%\r\n" +
                                "Заказов обновлено: " + affected);
                        }
                        else
                        {
                            Pause("Нет заказов, ожидающих подтверждения!");
                        }
                        selectItem = 0;
                        break;
                    case 7:
                        pending = FilterOrders(orders, 1);
                        if (pending.Count > 0)
                        {
                            PrintOrders(pending, discountSet);
                            order = ReadOrder(pending,
                                "Введите номер заказа: ");
                            if (!discountSet.Contains(order))
                            {
                                Pause("Сначала назначьте скидку " +
                                    "(пункт 6)!");
                            }
                            else
                            {
                                agent.ConfirmBooking(order);
                                Pause("Заказ подтвержден, стоимость: " +
                                    order.TotalCost + " руб.");
                            }
                        }
                        else
                        {
                            Pause("Нет заказов, ожидающих подтверждения!");
                        }
                        selectItem = 0;
                        break;
                    case 8:
                        pending = FilterOrders(orders, 2);
                        if (pending.Count > 0)
                        {
                            PrintOrders(pending, discountSet);
                            order = ReadOrder(pending,
                                "Введите номер заказа: ");
                            Console.WriteLine("1 - Наличный, " +
                                "2 - Безналичный");
                            kind = ReadInt("Выберите способ оплаты: ",
                                1, 2);
                            string method = kind == 1 ? Payment.Cash :
                                Payment.Card;
                            if (order.Customer.PayOrder(order, method))
                            {
                                Pause("Заказ оплачен!");
                            }
                            else
                            {
                                Pause("Оплата невозможна!");
                            }
                        }
                        else
                        {
                            Pause("Нет подтвержденных неоплаченных " +
                                "заказов!");
                        }
                        selectItem = 0;
                        break;
                    case 9:
                        if (orders.Count > 0)
                        {
                            PrintOrders(orders, discountSet);
                            Pause("");
                        }
                        else
                        {
                            Pause("Заказов нет!");
                        }
                        selectItem = 0;
                        break;
                    default:
                        selectItem = 0;
                        break;
                }
            }
        }
    }
}
