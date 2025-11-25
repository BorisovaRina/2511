using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp31
{
    // ======================== КЛАССЫ ========================

    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Faculty { get; set; }
        public double GPA { get; set; }
    }

    class Grade
    {
        public int StudentId { get; set; }
        public string Subject { get; set; }
        public int Mark { get; set; }
    }

    class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public int ManufacturerId { get; set; }
    }

    class Manufacturer
    {
        public int ManufacturerId { get; set; }
        public string Name { get; set; }
    }

    class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
    }

    class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
    }

    class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; }
    }

    class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
    }

    class Event
    {
        public int EventId { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
    }

    class Sale
    {
        public int SaleId { get; set; }
        public decimal Amount { get; set; }
        public DateTime SaleDate { get; set; }
    }

    class OrderDetail
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
    }

    class CaseInsensitiveComparer : IEqualityComparer<string>
    {
        public bool Equals(string x, string y) => string.Equals(x, y, StringComparison.OrdinalIgnoreCase);
        public int GetHashCode(string obj) => obj.ToLower().GetHashCode();
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите номер задания (1-100):");
            if (!int.TryParse(Console.ReadLine(), out int taskNumber))
            {
                Console.WriteLine("Неверный ввод.");
                return;
            }

            switch (taskNumber)
            {
                // Категория 1: Where (Фильтрация)
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 3: Task3(); break;
                case 4: Task4(); break;
                case 5: Task5(); break;
                case 6: Task6(); break;
                case 7: Task7(); break;
                case 8: Task8(); break;
                case 9: Task9(); break;
                case 10: Task10(); break;

                // Категория 2: Select (Проекция)
                case 11: Task11(); break;
                case 12: Task12(); break;
                case 13: Task13(); break;
                case 14: Task14(); break;
                case 15: Task15(); break;
                case 16: Task16(); break;
                case 17: Task17(); break;
                case 18: Task18(); break;
                case 19: Task19(); break;
                case 20: Task20(); break;

                // Категория 3: OrderBy/ThenBy (Сортировка)
                case 21: Task21(); break;
                case 22: Task22(); break;
                case 23: Task23(); break;
                case 24: Task24(); break;
                case 25: Task25(); break;
                case 26: Task26(); break;
                case 27: Task27(); break;
                case 28: Task28(); break;
                case 29: Task29(); break;
                case 30: Task30(); break;

                // Категория 4: GroupBy (Группировка)
                case 31: Task31(); break;
                case 32: Task32(); break;
                case 33: Task33(); break;
                case 34: Task34(); break;
                case 35: Task35(); break;
                case 36: Task36(); break;
                case 37: Task37(); break;
                case 38: Task38(); break;
                case 39: Task39(); break;
                case 40: Task40(); break;

                // Категория 5: Join (Объединение)
                case 41: Task41(); break;
                case 42: Task42(); break;
                case 43: Task43(); break;
                case 44: Task44(); break;
                case 45: Task45(); break;
                case 46: Task46(); break;
                case 47: Task47(); break;
                case 48: Task48(); break;
                case 49: Task49(); break;
                case 50: Task50(); break;

                // Категория 6: Aggregate Functions (Агрегирование)
                case 51: Task51(); break;
                case 52: Task52(); break;
                case 53: Task53(); break;
                case 54: Task54(); break;
                case 55: Task55(); break;
                case 56: Task56(); break;
                case 57: Task57(); break;
                case 58: Task58(); break;
                case 59: Task59(); break;
                case 60: Task60(); break;

                // Категория 7: Set Operations (Операции над множествами)
                case 61: Task61(); break;
                case 62: Task62(); break;
                case 63: Task63(); break;
                case 64: Task64(); break;
                case 65: Task65(); break;
                case 66: Task66(); break;
                case 67: Task67(); break;
                case 68: Task68(); break;

                // Категория 8: Partitioning (Партиционирование)
                case 69: Task69(); break;
                case 70: Task70(); break;
                case 71: Task71(); break;
                case 72: Task72(); break;
                case 73: Task73(); break;
                case 74: Task74(); break;
                case 75: Task75(); break;
                case 76: Task76(); break;

                // Категория 9: SelectMany (Разворачивание)
                case 77: Task77(); break;
                case 78: Task78(); break;
                case 79: Task79(); break;
                case 80: Task80(); break;
                case 81: Task81(); break;
                case 82: Task82(); break;
                case 83: Task83(); break;
                case 84: Task84(); break;

                // Категория 10: Quantifiers (Проверка условий)
                case 85: Task85(); break;
                case 86: Task86(); break;
                case 87: Task87(); break;
                case 88: Task88(); break;
                case 89: Task89(); break;
                case 90: Task90(); break;

                // Категория 11: Concatenation (Объединение)
                case 91: Task91(); break;
                case 92: Task92(); break;
                case 93: Task93(); break;
                case 94: Task94(); break;

                // Категория 12: Casting (Приведение типов)
                case 95: Task95(); break;
                case 96: Task96(); break;
                case 97: Task97(); break;
                case 98: Task98(); break;

                // Категория 13: Complex Queries (Сложные запросы)
                case 99: Task99(); break;
                case 100: Task100(); break;

                default:
                    Console.WriteLine("Неверный номер задания!");
                    break;
            }

            Console.ReadKey();
        }

        // ======================== КАТЕГОРИЯ 1: WHERE (ФИЛЬТРАЦИЯ) ========================

        static void Task1()
        {
            Console.WriteLine("\n=== Задание 1: Числа больше 50 ===");
            int[] numbers = { 10, 25, 50, 75, 100, 150 };
            var result = numbers.Where(n => n > 50).ToList();
            Console.WriteLine("Числа больше 50: " + string.Join(", ", result));
        }

        static void Task2()
        {
            Console.WriteLine("\n=== Задание 2: Четные числа ===");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var result = numbers.Where(n => n % 2 == 0).ToList();
            Console.WriteLine("Четные числа: " + string.Join(", ", result));
        }

        static void Task3()
        {
            Console.WriteLine("\n=== Задание 3: Строки начинающиеся с 'A' ===");
            string[] fruits = { "Apple", "Banana", "Apricot", "Orange", "Avocado" };
            var result = fruits.Where(s => s.StartsWith("A")).ToList();
            Console.WriteLine("Фрукты на A: " + string.Join(", ", result));
        }

        static void Task4()
        {
            Console.WriteLine("\n=== Задание 4: Люди старше 30 лет ===");
            List<Person> people = new List<Person>
            {
                new Person { Name = "Иван", Age = 25 },
                new Person { Name = "Мария", Age = 35 },
                new Person { Name = "Петр", Age = 42 },
                new Person { Name = "Анна", Age = 28 }
            };
            var result = people.Where(p => p.Age > 30).ToList();
            Console.WriteLine("Люди старше 30:");
            foreach (var person in result)
                Console.WriteLine($"{person.Name} - {person.Age} лет");
        }

        static void Task5()
        {
            Console.WriteLine("\n=== Задание 5: Числа делящиеся на 3 ===");
            int[] numbers = { 5, 9, 12, 15, 18, 20, 21, 25, 27, 30 };
            var result = numbers.Where(n => n % 3 == 0).ToList();
            Console.WriteLine("Числа делящиеся на 3: " + string.Join(", ", result));
        }

        static void Task6()
        {
            Console.WriteLine("\n=== Задание 6: Студенты с баллом выше 4.0 ===");
            List<Student> students = new List<Student>
            {
                new Student { StudentId = 1, Name = "Алексей", Faculty = "IT", GPA = 3.8 },
                new Student { StudentId = 2, Name = "Ольга", Faculty = "IT", GPA = 4.5 },
                new Student { StudentId = 3, Name = "Дмитрий", Faculty = "Physics", GPA = 4.2 },
                new Student { StudentId = 4, Name = "Екатерина", Faculty = "Math", GPA = 3.5 }
            };
            var result = students.Where(s => s.GPA > 4.0).ToList();
            Console.WriteLine("Студенты с баллом > 4.0:");
            foreach (var student in result)
                Console.WriteLine($"{student.Name} - {student.GPA}");
        }

        static void Task7()
        {
            Console.WriteLine("\n=== Задание 7: Строки длиной более 5 символов ===");
            string[] words = { "Hi", "Hello", "World", "Programming" };
            var result = words.Where(w => w.Length > 5).ToList();
            Console.WriteLine("Строки длиной > 5: " + string.Join(", ", result));
        }

        static void Task8()
        {
            Console.WriteLine("\n=== Задание 8: Товары с ценой от 100 до 500 ===");
            List<Product> products = new List<Product>
            {
                new Product { ProductId = 1, Name = "Книга", Price = 250, Category = "Books" },
                new Product { ProductId = 2, Name = "Ноутбук", Price = 45000, Category = "Electronics" },
                new Product { ProductId = 3, Name = "Мышь", Price = 350, Category = "Electronics" },
                new Product { ProductId = 4, Name = "Ручка", Price = 50, Category = "Stationery" },
                new Product { ProductId = 5, Name = "Клавиатура", Price = 1500, Category = "Electronics" }
            };
            var result = products.Where(p => p.Price >= 100 && p.Price <= 500).ToList();
            Console.WriteLine("Товары от 100 до 500 руб:");
            foreach (var product in result)
                Console.WriteLine($"{product.Name} - {product.Price} руб");
        }

        static void Task9()
        {
            Console.WriteLine("\n=== Задание 9: Положительные числа ===");
            int[] numbers = { -5, 10, -3, 0, 7, -8, 15, 2, -1 };
            var result = numbers.Where(n => n > 0).ToList();
            Console.WriteLine("Положительные числа: " + string.Join(", ", result));
        }

        static void Task10()
        {
            Console.WriteLine("\n=== Задание 10: Сотрудники с зарплатой выше среднего ===");
            List<Employee> employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, Name = "Сергей", Salary = 50000, Department = "IT" },
                new Employee { EmployeeId = 2, Name = "Наталья", Salary = 45000, Department = "HR" },
                new Employee { EmployeeId = 3, Name = "Игорь", Salary = 60000, Department = "IT" },
                new Employee { EmployeeId = 4, Name = "Светлана", Salary = 40000, Department = "HR" },
                new Employee { EmployeeId = 5, Name = "Андрей", Salary = 55000, Department = "Finance" }
            };
            decimal averageSalary = employees.Average(e => e.Salary);
            var result = employees.Where(e => e.Salary > averageSalary).ToList();
            Console.WriteLine($"Средняя зарплата: {averageSalary}");
            Console.WriteLine("Сотрудники с зарплатой выше среднего:");
            foreach (var emp in result)
                Console.WriteLine($"{emp.Name} - {emp.Salary} руб");
        }

        // ======================== КАТЕГОРИЯ 2: SELECT (ПРОЕКЦИЯ) ========================

        static void Task11()
        {
            Console.WriteLine("\n=== Задание 11: Квадраты чисел ===");
            int[] numbers = { 1, 2, 3, 4, 5 };
            var result = numbers.Select(n => n * n).ToList();
            Console.WriteLine("Квадраты: " + string.Join(", ", result));
        }

        static void Task12()
        {
            Console.WriteLine("\n=== Задание 12: Только имена ===");
            List<Person> people = new List<Person>
            {
                new Person { Name = "Иван", Age = 25 },
                new Person { Name = "Мария", Age = 35 },
                new Person { Name = "Петр", Age = 42 }
            };
            var result = people.Select(p => p.Name).ToList();
            Console.WriteLine("Имена: " + string.Join(", ", result));
        }

        static void Task13()
        {
            Console.WriteLine("\n=== Задание 13: Форматирование Name-Age ===");
            List<Person> people = new List<Person>
            {
                new Person { Name = "Иван", Age = 25 },
                new Person { Name = "Мария", Age = 35 },
                new Person { Name = "Петр", Age = 42 }
            };
            var result = people.Select(p => $"{p.Name} - {p.Age}").ToList();
            Console.WriteLine("Информация:");
            foreach (var item in result)
                Console.WriteLine(item);
        }

        static void Task14()
        {
            Console.WriteLine("\n=== Задание 14: Длины строк ===");
            string[] words = { "Hi", "Hello", "World", "Programming" };
            var result = words.Select(w => new { Word = w, Length = w.Length }).ToList();
            Console.WriteLine("Слова и их длины:");
            foreach (var item in result)
                Console.WriteLine($"{item.Word} - {item.Length}");
        }

        static void Task15()
        {
            Console.WriteLine("\n=== Задание 15: Выбранные свойства ===");
            List<Employee> employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, Name = "Сергей", Salary = 50000, Department = "IT" },
                new Employee { EmployeeId = 2, Name = "Наталья", Salary = 45000, Department = "HR" },
                new Employee { EmployeeId = 3, Name = "Игорь", Salary = 60000, Department = "IT" }
            };
            var result = employees.Select(e => new { e.Name, e.Salary, e.Department }).ToList();
            Console.WriteLine("Выбранные свойства сотрудников:");
            foreach (var emp in result)
                Console.WriteLine($"{emp.Name} - {emp.Salary} руб, отдел: {emp.Department}");
        }

        static void Task16()
        {
            Console.WriteLine("\n=== Задание 16: Конвертация в доллары ===");
            decimal[] prices = { 100, 500, 1000, 5000 };
            var result = prices.Select(p => new { RUB = p, USD = p / 100 }).ToList();
            Console.WriteLine("Цены в рублях и долларах:");
            foreach (var price in result)
                Console.WriteLine($"{price.RUB} руб = {price.USD} $");
        }

        static void Task17()
        {
            Console.WriteLine("\n=== Задание 17: Анонимные типы ===");
            List<Student> students = new List<Student>
            {
                new Student { StudentId = 1, Name = "Алексей", Faculty = "IT", GPA = 3.8 },
                new Student { StudentId = 2, Name = "Ольга", Faculty = "IT", GPA = 4.5 },
                new Student { StudentId = 3, Name = "Дмитрий", Faculty = "Physics", GPA = 4.2 }
            };
            var result = students.Select(s => new { FullName = $"{s.Name} ({s.Faculty})", s.GPA }).ToList();
            Console.WriteLine("Анонимные типы студентов:");
            foreach (var student in result)
                Console.WriteLine($"{student.FullName} - {student.GPA}");
        }

        static void Task18()
        {
            Console.WriteLine("\n=== Задание 18: Префикс к строкам ===");
            string[] items = { "Яблоко", "Банан", "Апельсин" };
            var result = items.Select(i => "Фрукт: " + i).ToList();
            Console.WriteLine("Строки с префиксом:");
            foreach (var item in result)
                Console.WriteLine(item);
        }

        static void Task19()
        {
            Console.WriteLine("\n=== Задание 19: Email форматирование ===");
            List<Customer> customers = new List<Customer>
            {
                new Customer { CustomerId = 1, Name = "john@example.com" },
                new Customer { CustomerId = 2, Name = "maria@example.com" },
                new Customer { CustomerId = 3, Name = "petr@test.org" }
            };
            var result = customers.Select(c => new {
                UserID = $"ID-{c.CustomerId:D4}",
                EmailDomain = c.Name.Split('@')[1]
            }).ToList();
            Console.WriteLine("Форматированные emails:");
            foreach (var customer in result)
                Console.WriteLine($"{customer.UserID} - домен: {customer.EmailDomain}");
        }

        static void Task20()
        {
            Console.WriteLine("\n=== Задание 20: Список кортежей ===");
            List<Person> people = new List<Person>
            {
                new Person { Name = "Иван", Age = 25 },
                new Person { Name = "Мария", Age = 35 },
                new Person { Name = "Петр", Age = 42 }
            };
            var result = people.Select(p => (Name: p.Name, Age: p.Age)).ToList();
            Console.WriteLine("Кортежи (Name, Age):");
            foreach (var tuple in result)
                Console.WriteLine($"({tuple.Name}, {tuple.Age})");
        }

        // ======================== КАТЕГОРИЯ 3: ORDERBY/THENBY (СОРТИРОВКА) ========================

        static void Task21()
        {
            Console.WriteLine("\n=== Задание 21: Сортировка по возрастанию ===");
            int[] numbers = { 5, 2, 8, 1, 9 };
            var result = numbers.OrderBy(n => n).ToList();
            Console.WriteLine("Отсортировано (возрастание): " + string.Join(", ", result));
        }

        static void Task22()
        {
            Console.WriteLine("\n=== Задание 22: Сортировка имен Z-A ===");
            string[] names = { "Анна", "Виктор", "Борис", "Галина", "Дмитрий" };
            var result = names.OrderByDescending(n => n).ToList();
            Console.WriteLine("Отсортировано (Z-A): " + string.Join(", ", result));
        }

        static void Task23()
        {
            Console.WriteLine("\n=== Задание 23: Многоуровневая сортировка Person ===");
            List<Person> people = new List<Person>
            {
                new Person { Name = "Иван", Age = 30 },
                new Person { Name = "Петр", Age = 25 },
                new Person { Name = "Анна", Age = 30 },
                new Person { Name = "Мария", Age = 25 },
                new Person { Name = "Борис", Age = 25 }
            };
            var result = people.OrderBy(p => p.Age).ThenBy(p => p.Name).ToList();
            Console.WriteLine("Отсортировано (по возрасту, потом по имени):");
            foreach (var person in result)
                Console.WriteLine($"{person.Name} - {person.Age} лет");
        }

        static void Task24()
        {
            Console.WriteLine("\n=== Задание 24: Сортировка по длине строк ===");
            string[] words = { "Hello", "Hi", "Programming", "C", "World" };
            var result = words.OrderBy(w => w.Length).ToList();
            Console.WriteLine("Отсортировано по длине:");
            foreach (var word in result)
                Console.WriteLine($"{word} ({word.Length} символов)");
        }

        static void Task25()
        {
            Console.WriteLine("\n=== Задание 25: Сортировка по цене убыванию ===");
            List<Product> products = new List<Product>
            {
                new Product { ProductId = 1, Name = "Ноутбук", Price = 45000, Category = "Electronics" },
                new Product { ProductId = 2, Name = "Мышь", Price = 350, Category = "Electronics" },
                new Product { ProductId = 3, Name = "Монитор", Price = 15000, Category = "Electronics" },
                new Product { ProductId = 4, Name = "Ручка", Price = 50, Category = "Stationery" },
                new Product { ProductId = 5, Name = "Клавиатура", Price = 1500, Category = "Electronics" }
            };
            var result = products.OrderByDescending(p => p.Price).ToList();
            Console.WriteLine("Товары по цене (убывание):");
            foreach (var product in result)
                Console.WriteLine($"{product.Name} - {product.Price} руб");
        }

        static void Task26()
        {
            Console.WriteLine("\n=== Задание 26: Студенты по баллам и фамилии ===");
            List<Student> students = new List<Student>
            {
                new Student { StudentId = 1, Name = "Петров Алексей", LastName = "Петров", Faculty = "IT", GPA = 4.5 },
                new Student { StudentId = 2, Name = "Сидорова Ольга", LastName = "Сидорова", Faculty = "IT", GPA = 4.5 },
                new Student { StudentId = 3, Name = "Иванов Дмитрий", LastName = "Иванов", Faculty = "Physics", GPA = 4.2 },
                new Student { StudentId = 4, Name = "Волкова Екатерина", LastName = "Волкова", Faculty = "Math", GPA = 4.5 }
            };
            var result = students.OrderByDescending(s => s.GPA).ThenBy(s => s.LastName).ToList();
            Console.WriteLine("Студенты (по баллам убыв, потом по имени):");
            foreach (var student in result)
                Console.WriteLine($"{student.Name} - {student.GPA}");
        }

        static void Task27()
        {
            Console.WriteLine("\n=== Задание 27: Сортировка по количеству делителей ===");
            int[] numbers = { 12, 5, 24, 7, 18, 9, 11 };

            int CountDivisors(int n)
            {
                int count = 0;
                for (int i = 1; i <= n; i++)
                    if (n % i == 0) count++;
                return count;
            }

            var result = numbers.OrderBy(n => CountDivisors(n)).ThenBy(n => n).ToList();
            Console.WriteLine("Числа по количеству делителей:");
            foreach (var num in result)
                Console.WriteLine($"{num} (делителей: {CountDivisors(num)})");
        }

        static void Task28()
        {
            Console.WriteLine("\n=== Задание 28: Сотрудники по отделу и зарплате ===");
            List<Employee> employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, Name = "Сергей", Salary = 50000, Department = "IT" },
                new Employee { EmployeeId = 2, Name = "Наталья", Salary = 45000, Department = "HR" },
                new Employee { EmployeeId = 3, Name = "Игорь", Salary = 60000, Department = "IT" },
                new Employee { EmployeeId = 4, Name = "Светлана", Salary = 40000, Department = "HR" },
                new Employee { EmployeeId = 5, Name = "Андрей", Salary = 55000, Department = "Finance" }
            };
            var result = employees.OrderBy(e => e.Department).ThenByDescending(e => e.Salary).ToList();
            Console.WriteLine("Сотрудники (по отделу, потом по зарплате):");
            foreach (var emp in result)
                Console.WriteLine($"{emp.Department}: {emp.Name} - {emp.Salary} руб");
        }

        static void Task29()
        {
            Console.WriteLine("\n=== Задание 29: Хронологическая сортировка дат ===");
            DateTime[] dates =
            {
                new DateTime(2024, 3, 15),
                new DateTime(2024, 1, 10),
                new DateTime(2024, 5, 20),
                new DateTime(2024, 2, 28)
            };
            var result = dates.OrderBy(d => d).ToList();
            Console.WriteLine("Даты в хронологическом порядке:");
            foreach (var date in result)
                Console.WriteLine(date.ToString("dd.MM.yyyy"));
        }

        static void Task30()
        {
            Console.WriteLine("\n=== Задание 30: Продукты по категории и популярности ===");
            List<Product> products = new List<Product>
            {
                new Product { ProductId = 1, Name = "Ноутбук", Category = "Электроника", Price = 45000 },
                new Product { ProductId = 2, Name = "Яблоко", Category = "Фрукты", Price = 80 },
                new Product { ProductId = 3, Name = "Монитор", Category = "Электроника", Price = 15000 },
                new Product { ProductId = 4, Name = "Банан", Category = "Фрукты", Price = 90 },
                new Product { ProductId = 5, Name = "Клавиатура", Category = "Электроника", Price = 1500 }
            };
            var result = products.OrderBy(p => p.Category).ThenByDescending(p => p.Price).ToList();
            Console.WriteLine("Продукты (по категории, потом по цене убыв):");
            foreach (var product in result)
                Console.WriteLine($"{product.Category}: {product.Name} - {product.Price} руб");
        }

        // ======================== КАТЕГОРИЯ 4: GROUPBY (ГРУППИРОВКА) ========================

        static void Task31()
        {
            Console.WriteLine("\n=== Задание 31: Группировка по четности ===");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var result = numbers
                .GroupBy(n => n % 2 == 0 ? "Четные" : "Нечетные")
                .Select(g => new { Type = g.Key, Numbers = g.ToList() })
                .ToList();

            Console.WriteLine("Группировка по четности:");
            foreach (var group in result)
            {
                Console.WriteLine($"{group.Type}: {string.Join(", ", group.Numbers)}");
            }
        }

        static void Task32()
        {
            Console.WriteLine("\n=== Задание 32: Группировка Person по возрасту ===");
            List<Person> people = new List<Person>
            {
                new Person { Name = "Иван", Age = 25 },
                new Person { Name = "Петр", Age = 25 },
                new Person { Name = "Мария", Age = 30 },
                new Person { Name = "Анна", Age = 30 },
                new Person { Name = "Борис", Age = 35 }
            };

            var result = people
                .GroupBy(p => p.Age)
                .Select(g => new { Age = g.Key, People = g.Select(p => p.Name).ToList() })
                .OrderBy(g => g.Age)
                .ToList();

            Console.WriteLine("Группировка по возрасту:");
            foreach (var group in result)
            {
                Console.WriteLine($"Возраст {group.Age}: {string.Join(", ", group.People)}");
            }
        }

        static void Task33()
        {
            Console.WriteLine("\n=== Задание 33: Группировка товаров по категориям ===");
            List<Product> products = new List<Product>
            {
                new Product { ProductId = 1, Name = "Ноутбук", Category = "Электроника", Price = 45000 },
                new Product { ProductId = 2, Name = "Мышь", Category = "Электроника", Price = 350 },
                new Product { ProductId = 3, Name = "Монитор", Category = "Электроника", Price = 15000 },
                new Product { ProductId = 4, Name = "Яблоко", Category = "Фрукты", Price = 80 },
                new Product { ProductId = 5, Name = "Банан", Category = "Фрукты", Price = 90 },
                new Product { ProductId = 6, Name = "Книга", Category = "Книги", Price = 500 }
            };

            var result = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count(), Products = g.Select(p => p.Name).ToList() })
                .OrderBy(g => g.Category)
                .ToList();

            Console.WriteLine("Товары по категориям:");
            foreach (var group in result)
            {
                Console.WriteLine($"{group.Category} ({group.Count} шт.): {string.Join(", ", group.Products)}");
            }
        }

        static void Task34()
        {
            Console.WriteLine("\n=== Задание 34: Средний балл по факультетам ===");
            List<Student> students = new List<Student>
            {
                new Student { StudentId = 1, Name = "Алексей", Faculty = "IT", GPA = 3.8 },
                new Student { StudentId = 2, Name = "Ольга", Faculty = "IT", GPA = 4.5 },
                new Student { StudentId = 3, Name = "Дмитрий", Faculty = "Physics", GPA = 4.2 },
                new Student { StudentId = 4, Name = "Екатерина", Faculty = "Physics", GPA = 3.5 },
                new Student { StudentId = 5, Name = "Иван", Faculty = "Math", GPA = 4.0 }
            };

            var result = students
                .GroupBy(s => s.Faculty)
                .Select(g => new { Faculty = g.Key, AverageGPA = Math.Round(g.Average(s => s.GPA), 2), Count = g.Count() })
                .OrderBy(g => g.Faculty)
                .ToList();

            Console.WriteLine("Средний балл по факультетам:");
            foreach (var group in result)
            {
                Console.WriteLine($"{group.Faculty}: средний балл = {group.AverageGPA} (студентов: {group.Count})");
            }
        }

        static void Task35()
        {
            Console.WriteLine("\n=== Задание 35: Сумма зарплат по отделам ===");
            List<Employee> employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, Name = "Сергей", Salary = 50000, Department = "IT" },
                new Employee { EmployeeId = 2, Name = "Наталья", Salary = 45000, Department = "HR" },
                new Employee { EmployeeId = 3, Name = "Игорь", Salary = 60000, Department = "IT" },
                new Employee { EmployeeId = 4, Name = "Светлана", Salary = 40000, Department = "HR" },
                new Employee { EmployeeId = 5, Name = "Андрей", Salary = 55000, Department = "Finance" }
            };

            var result = employees
                .GroupBy(e => e.Department)
                .Select(g => new {
                    Department = g.Key,
                    TotalSalary = g.Sum(e => e.Salary),
                    Count = g.Count(),
                    AvgSalary = Math.Round(g.Average(e => e.Salary), 0)
                })
                .OrderBy(g => g.Department)
                .ToList();

            Console.WriteLine("Сумма зарплат по отделам:");
            foreach (var group in result)
            {
                Console.WriteLine($"{group.Department}: всего {group.TotalSalary} руб ({group.Count} сотр., средняя {group.AvgSalary} руб)");
            }
        }

        static void Task36()
        {
            Console.WriteLine("\n=== Задание 36: Самый дорогой заказ по клиентам ===");
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, CustomerId = 1, ProductId = 1, Amount = 5000, OrderDate = new DateTime(2024, 1, 10) },
                new Order { OrderId = 2, CustomerId = 1, ProductId = 2, Amount = 3000, OrderDate = new DateTime(2024, 1, 15) },
                new Order { OrderId = 3, CustomerId = 2, ProductId = 3, Amount = 10000, OrderDate = new DateTime(2024, 1, 20) },
                new Order { OrderId = 4, CustomerId = 2, ProductId = 4, Amount = 2000, OrderDate = new DateTime(2024, 2, 05) },
                new Order { OrderId = 5, CustomerId = 3, ProductId = 5, Amount = 8000, OrderDate = new DateTime(2024, 2, 10) }
            };

            var result = orders
                .GroupBy(o => o.CustomerId)
                .Select(g => new {
                    CustomerId = g.Key,
                    MaxOrder = g.Max(o => o.Amount),
                    OrderCount = g.Count(),
                    TotalAmount = g.Sum(o => o.Amount)
                })
                .OrderBy(g => g.CustomerId)
                .ToList();

            Console.WriteLine("Максимальный заказ по клиентам:");
            foreach (var group in result)
            {
                Console.WriteLine($"Клиент {group.CustomerId}: макс заказ {group.MaxOrder} руб (всего заказов: {group.OrderCount}, сумма: {group.TotalAmount} руб)");
            }
        }

        static void Task37()
        {
            Console.WriteLine("\n=== Задание 37: Группировка строк по первой букве ===");
            string[] words = { "Apple", "Apricot", "Banana", "Blueberry", "Cherry", "Carrot", "Date" };

            var result = words
                .GroupBy(w => w[0])
                .Select(g => new { Letter = g.Key, Words = g.ToList() })
                .OrderBy(g => g.Letter)
                .ToList();

            Console.WriteLine("Группировка по первой букве:");
            foreach (var group in result)
            {
                Console.WriteLine($"{group.Letter}: {string.Join(", ", group.Words)}");
            }
        }

        static void Task38()
        {
            Console.WriteLine("\n=== Задание 38: События по датам ===");
            List<Event> events = new List<Event>
            {
                new Event { EventId = 1, EventName = "Meeting", EventDate = new DateTime(2024, 1, 10) },
                new Event { EventId = 2, EventName = "Conference", EventDate = new DateTime(2024, 1, 10) },
                new Event { EventId = 3, EventName = "Lunch", EventDate = new DateTime(2024, 1, 15) },
                new Event { EventId = 4, EventName = "Workshop", EventDate = new DateTime(2024, 1, 15) },
                new Event { EventId = 5, EventName = "Training", EventDate = new DateTime(2024, 1, 15) },
                new Event { EventId = 6, EventName = "Demo", EventDate = new DateTime(2024, 1, 20) }
            };

            var result = events
                .GroupBy(e => e.EventDate.Date)
                .Select(g => new {
                    Date = g.Key.ToString("dd.MM.yyyy"),
                    Count = g.Count(),
                    Events = g.Select(e => e.EventName).ToList()
                })
                .OrderBy(g => g.Date)
                .ToList();

            Console.WriteLine("События по датам:");
            foreach (var group in result)
            {
                Console.WriteLine($"{group.Date} ({group.Count} событий): {string.Join(", ", group.Events)}");
            }
        }

        static void Task39()
        {
            Console.WriteLine("\n=== Задание 39: Продажи по месяцам ===");
            List<Sale> sales = new List<Sale>
            {
                new Sale { SaleId = 1, Amount = 10000, SaleDate = new DateTime(2024, 1, 10) },
                new Sale { SaleId = 2, Amount = 15000, SaleDate = new DateTime(2024, 1, 20) },
                new Sale { SaleId = 3, Amount = 20000, SaleDate = new DateTime(2024, 2, 05) },
                new Sale { SaleId = 4, Amount = 18000, SaleDate = new DateTime(2024, 2, 15) },
                new Sale { SaleId = 5, Amount = 25000, SaleDate = new DateTime(2024, 3, 10) }
            };

            var result = sales
                .GroupBy(s => new { s.SaleDate.Year, s.SaleDate.Month })
                .Select(g => new {
                    Month = $"{g.Key.Month:D2}.{g.Key.Year}",
                    TotalSales = g.Sum(s => s.Amount),
                    Count = g.Count()
                })
                .OrderBy(g => g.Month)
                .ToList();

            Console.WriteLine("Продажи по месяцам:");
            foreach (var group in result)
            {
                Console.WriteLine($"{group.Month}: сумма {group.TotalSales} руб ({group.Count} продаж)");
            }
        }

        static void Task40()
        {
            Console.WriteLine("\n=== Задание 40: Двухуровневая группировка ===");
            List<Product> products = new List<Product>
            {
                new Product { ProductId = 1, Name = "Ноутбук", Category = "Электроника", SubCategory = "Компьютеры", Price = 45000 },
                new Product { ProductId = 2, Name = "Мышь", Category = "Электроника", SubCategory = "Периферия", Price = 350 },
                new Product { ProductId = 3, Name = "Монитор", Category = "Электроника", SubCategory = "Мониторы", Price = 15000 },
                new Product { ProductId = 4, Name = "Яблоко", Category = "Фрукты", SubCategory = "Красные", Price = 80 },
                new Product { ProductId = 5, Name = "Банан", Category = "Фрукты", SubCategory = "Желтые", Price = 90 }
            };

            var result = products
                .GroupBy(p => p.Category)
                .Select(g => new {
                    Category = g.Key,
                    SubCategories = g
                        .GroupBy(p => p.SubCategory)
                        .Select(sg => new {
                            SubCategory = sg.Key,
                            Products = sg.Select(p => p.Name).ToList(),
                            Count = sg.Count()
                        })
                        .ToList()
                })
                .ToList();

            Console.WriteLine("Двухуровневая группировка (категория -> подкатегория):");
            foreach (var category in result)
            {
                Console.WriteLine($"\n{category.Category}:");
                foreach (var subcat in category.SubCategories)
                {
                    Console.WriteLine($"  {subcat.SubCategory} ({subcat.Count}): {string.Join(", ", subcat.Products)}");
                }
            }
        }

        // ======================== КАТЕГОРИЯ 5: JOIN (ОБЪЕДИНЕНИЕ) ========================

        static void Task41()
        {
            Console.WriteLine("\n=== Задание 41: Студенты с оценками (Inner Join) ===");
            List<Student> students = new List<Student>
            {
                new Student { StudentId = 1, Name = "Алексей", Faculty = "IT", GPA = 3.8 },
                new Student { StudentId = 2, Name = "Ольга", Faculty = "IT", GPA = 4.5 },
                new Student { StudentId = 3, Name = "Дмитрий", Faculty = "Physics", GPA = 4.2 }
            };

            List<Grade> grades = new List<Grade>
            {
                new Grade { StudentId = 1, Subject = "C#", Mark = 85 },
                new Grade { StudentId = 1, Subject = "Database", Mark = 90 },
                new Grade { StudentId = 2, Subject = "C#", Mark = 95 },
                new Grade { StudentId = 3, Subject = "Physics", Mark = 88 }
            };

            var result = students
                .Join(grades,
                    s => s.StudentId,
                    g => g.StudentId,
                    (s, g) => new { StudentName = s.Name, g.Subject, g.Mark })
                .ToList();

            Console.WriteLine("Студенты и их оценки:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.StudentName}: {item.Subject} - {item.Mark}");
            }
        }

        static void Task42()
        {
            Console.WriteLine("\n=== Задание 42: Employees и Departments (Inner Join) ===");
            List<Employee> employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, Name = "Сергей", Salary = 50000, DepartmentId = 1, Department = "IT" },
                new Employee { EmployeeId = 2, Name = "Наталья", Salary = 45000, DepartmentId = 2, Department = "HR" },
                new Employee { EmployeeId = 3, Name = "Игорь", Salary = 60000, DepartmentId = 1, Department = "IT" }
            };

            List<Department> departments = new List<Department>
            {
                new Department { DepartmentId = 1, Name = "IT" },
                new Department { DepartmentId = 2, Name = "HR" },
                new Department { DepartmentId = 3, Name = "Finance" }
            };

            var result = employees
                .Join(departments,
                    e => e.DepartmentId,
                    d => d.DepartmentId,
                    (e, d) => new { EmployeeName = e.Name, EmployeeSalary = e.Salary, DepartmentName = d.Name })
                .OrderBy(x => x.EmployeeName)
                .ToList();

            Console.WriteLine("Сотрудники и отделы:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.EmployeeName}: {item.DepartmentName} отдел - {item.EmployeeSalary} руб");
            }
        }

        static void Task43()
        {
            Console.WriteLine("\n=== Задание 43: Клиенты и заказы (Left Join) ===");
            List<Customer> customers = new List<Customer>
            {
                new Customer { CustomerId = 1, Name = "Иван" },
                new Customer { CustomerId = 2, Name = "Мария" },
                new Customer { CustomerId = 3, Name = "Петр" }
            };

            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, CustomerId = 1, ProductId = 1, Amount = 5000, OrderDate = new DateTime(2024, 1, 10) },
                new Order { OrderId = 2, CustomerId = 1, ProductId = 2, Amount = 3000, OrderDate = new DateTime(2024, 1, 15) },
                new Order { OrderId = 3, CustomerId = 2, ProductId = 3, Amount = 10000, OrderDate = new DateTime(2024, 1, 20) }
            };

            var result = customers
                .GroupJoin(orders,
                    c => c.CustomerId,
                    o => o.CustomerId,
                    (c, o) => new {
                        CustomerName = c.Name,
                        OrderCount = o.Count(),
                        TotalAmount = o.Sum(x => x.Amount),
                        Orders = o.Select(x => $"Order {x.OrderId}: {x.Amount}").ToList()
                    })
                .ToList();

            Console.WriteLine("Клиенты и их заказы (Left Join):");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.CustomerName}: {item.OrderCount} заказов, сумма {item.TotalAmount} руб");
                if (item.Orders.Count > 0)
                    Console.WriteLine($"  Заказы: {string.Join(", ", item.Orders)}");
                else
                    Console.WriteLine("  Нет заказов");
            }
        }

        static void Task44()
        {
            Console.WriteLine("\n=== Задание 44: Товары и производители ===");
            List<Product> products = new List<Product>
            {
                new Product { ProductId = 1, Name = "Ноутбук", Category = "Электроника", ManufacturerId = 1, Price = 45000 },
                new Product { ProductId = 2, Name = "Мышь", Category = "Электроника", ManufacturerId = 2, Price = 350 },
                new Product { ProductId = 3, Name = "Монитор", Category = "Электроника", ManufacturerId = 1, Price = 15000 }
            };

            List<Manufacturer> manufacturers = new List<Manufacturer>
            {
                new Manufacturer { ManufacturerId = 1, Name = "Dell" },
                new Manufacturer { ManufacturerId = 2, Name = "Logitech" }
            };

            var result = products
                .Join(manufacturers,
                    p => p.ManufacturerId,
                    m => m.ManufacturerId,
                    (p, m) => new { ProductName = p.Name, ProductPrice = p.Price, ManufacturerName = m.Name })
                .ToList();

            Console.WriteLine("Товары и производители:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.ProductName} ({item.ManufacturerName}) - {item.ProductPrice} руб");
            }
        }

        static void Task45()
        {
            Console.WriteLine("\n=== Задание 45: Объединение с составным ключом ===");
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, CustomerId = 1, ProductId = 1, Amount = 5000, OrderDate = new DateTime(2024, 1, 10) },
                new Order { OrderId = 2, CustomerId = 1, ProductId = 2, Amount = 3000, OrderDate = new DateTime(2024, 1, 15) },
                new Order { OrderId = 3, CustomerId = 2, ProductId = 1, Amount = 10000, OrderDate = new DateTime(2024, 1, 20) }
            };

            List<OrderDetail> details = new List<OrderDetail>
            {
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1 },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 2 },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 1 }
            };

            var result = orders
                .Join(details,
                    o => new { o.OrderId, o.ProductId },
                    d => new { d.OrderId, d.ProductId },
                    (o, d) => new { o.OrderId, o.CustomerId, o.Amount, DetailId = d.OrderDetailId })
                .ToList();

            Console.WriteLine("Заказы с деталями (составной ключ):");
            foreach (var item in result)
            {
                Console.WriteLine($"Order {item.OrderId} (Detail {item.DetailId}): Customer {item.CustomerId}, Amount {item.Amount}");
            }
        }

        static void Task46()
        {
            Console.WriteLine("\n=== Задание 46: Три таблицы ===");
            List<Customer> customers = new List<Customer>
            {
                new Customer { CustomerId = 1, Name = "Иван" },
                new Customer { CustomerId = 2, Name = "Мария" }
            };

            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, CustomerId = 1, ProductId = 1, Amount = 5000, OrderDate = new DateTime(2024, 1, 10) },
                new Order { OrderId = 2, CustomerId = 2, ProductId = 2, Amount = 3000, OrderDate = new DateTime(2024, 1, 15) }
            };

            List<Product> products = new List<Product>
            {
                new Product { ProductId = 1, Name = "Ноутбук", Category = "Электроника", ManufacturerId = 1, Price = 45000 },
                new Product { ProductId = 2, Name = "Мышь", Category = "Электроника", ManufacturerId = 2, Price = 350 }
            };

            var result = customers
                .Join(orders,
                    c => c.CustomerId,
                    o => o.CustomerId,
                    (c, o) => new { Customer = c, Order = o })
                .Join(products,
                    co => co.Order.ProductId,
                    p => p.ProductId,
                    (co, p) => new {
                        CustomerName = co.Customer.Name,
                        OrderId = co.Order.OrderId,
                        ProductName = p.Name,
                        Amount = co.Order.Amount
                    })
                .ToList();

            Console.WriteLine("Клиенты, заказы и товары:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.CustomerName}: Order {item.OrderId} - {item.ProductName} ({item.Amount} руб)");
            }
        }

        static void Task47()
        {
            Console.WriteLine("\n=== Задание 47: GroupJoin ===");
            List<Customer> customers = new List<Customer>
            {
                new Customer { CustomerId = 1, Name = "Иван" },
                new Customer { CustomerId = 2, Name = "Мария" },
                new Customer { CustomerId = 3, Name = "Петр" }
            };

            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, CustomerId = 1, ProductId = 1, Amount = 5000, OrderDate = new DateTime(2024, 1, 10) },
                new Order { OrderId = 2, CustomerId = 1, ProductId = 2, Amount = 3000, OrderDate = new DateTime(2024, 1, 15) },
                new Order { OrderId = 3, CustomerId = 2, ProductId = 3, Amount = 10000, OrderDate = new DateTime(2024, 1, 20) }
            };

            var result = customers
                .GroupJoin(orders,
                    c => c.CustomerId,
                    o => o.CustomerId,
                    (c, orderGroup) => new {
                        CustomerName = c.Name,
                        OrderCount = orderGroup.Count(),
                        TotalAmount = orderGroup.Sum(o => o.Amount),
                        Orders = orderGroup.Select(o => $"#{o.OrderId}: {o.Amount}").ToList()
                    })
                .ToList();

            Console.WriteLine("GroupJoin - Клиенты с их заказами:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.CustomerName}: {item.OrderCount} заказов, сумма {item.TotalAmount} руб");
                if (item.Orders.Count > 0)
                    Console.WriteLine($"  {string.Join(", ", item.Orders)}");
            }
        }

        static void Task48()
        {
            Console.WriteLine("\n=== Задание 48: Кросс-соединение ===");
            List<string> sizes = new List<string> { "S", "M", "L" };
            List<string> colors = new List<string> { "Red", "Blue", "Green" };

            var result = sizes
                .SelectMany(s => colors,
                    (s, c) => new { Size = s, Color = c })
                .ToList();

            Console.WriteLine("Кросс-соединение (размеры x цвета):");
            foreach (var item in result)
            {
                Console.WriteLine($"Size {item.Size} - Color {item.Color}");
            }
        }

        static void Task49()
        {
            Console.WriteLine("\n=== Задание 49: Join с фильтрацией ===");
            List<Employee> employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, Name = "Сергей", Salary = 50000, DepartmentId = 1, Department = "IT" },
                new Employee { EmployeeId = 2, Name = "Наталья", Salary = 45000, DepartmentId = 2, Department = "HR" },
                new Employee { EmployeeId = 3, Name = "Игорь", Salary = 60000, DepartmentId = 1, Department = "IT" },
                new Employee { EmployeeId = 4, Name = "Светлана", Salary = 40000, DepartmentId = 2, Department = "HR" }
            };

            List<Department> departments = new List<Department>
            {
                new Department { DepartmentId = 1, Name = "IT" },
                new Department { DepartmentId = 2, Name = "HR" }
            };

            var result = employees
                .Where(e => e.Salary > 45000)
                .Join(departments,
                    e => e.DepartmentId,
                    d => d.DepartmentId,
                    (e, d) => new { EmployeeName = e.Name, EmployeeSalary = e.Salary, DepartmentName = d.Name })
                .ToList();

            Console.WriteLine("Join с фильтрацией (зарплата > 45000):");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.EmployeeName}: {item.DepartmentName} - {item.EmployeeSalary} руб");
            }
        }

        static void Task50()
        {
            Console.WriteLine("\n=== Задание 50: Объединение разных структур ===");
            List<Customer> customers = new List<Customer>
            {
                new Customer { CustomerId = 1, Name = "Иван" },
                new Customer { CustomerId = 2, Name = "Мария" }
            };

            List<Employee> employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, Name = "Сергей", Salary = 50000, DepartmentId = 1, Department = "IT" },
                new Employee { EmployeeId = 2, Name = "Наталья", Salary = 45000, DepartmentId = 2, Department = "HR" }
            };

            var customerData = customers.Select(c => new { Name = c.Name, Type = "Customer", Id = c.CustomerId }).ToList();
            var employeeData = employees.Select(e => new { Name = e.Name, Type = "Employee", Id = e.EmployeeId }).ToList();

            var result = customerData.Concat(employeeData).OrderBy(x => x.Type).ThenBy(x => x.Name).ToList();

            Console.WriteLine("Объединение клиентов и сотрудников:");
            foreach (var item in result)
            {
                Console.WriteLine($"({item.Type}) {item.Name} - ID {item.Id}");
            }
        }

        // ======================== КАТЕГОРИЯ 6: AGGREGATE FUNCTIONS (АГРЕГИРОВАНИЕ) ========================

        static void Task51()
        {
            Console.WriteLine("\n=== Задание 51: Сумма всех чисел ===");
            int[] numbers = { 1, 2, 3, 4, 5 };
            int sum = numbers.Sum();
            Console.WriteLine("Числа: " + string.Join(", ", numbers));
            Console.WriteLine("Сумма: " + sum);
        }

        static void Task52()
        {
            Console.WriteLine("\n=== Задание 52: Среднее значение ===");
            int[] numbers = { 10, 20, 30, 40, 50 };
            double average = numbers.Average();
            Console.WriteLine("Числа: " + string.Join(", ", numbers));
            Console.WriteLine("Среднее значение: " + average);
        }

        static void Task53()
        {
            Console.WriteLine("\n=== Задание 53: Максимум и минимум ===");
            int[] numbers = { 5, 12, -3, 27, 0, 9 };
            int min = numbers.Min();
            int max = numbers.Max();
            Console.WriteLine("Числа: " + string.Join(", ", numbers));
            Console.WriteLine("Минимум: " + min);
            Console.WriteLine("Максимум: " + max);
        }

        static void Task54()
        {
            Console.WriteLine("\n=== Задание 54: Количество элементов, удовлетворяющих условию ===");
            int[] numbers = { 1, 5, 10, 15, 20, 25, 30 };
            int count = numbers.Count(n => n > 10);
            Console.WriteLine("Числа: " + string.Join(", ", numbers));
            Console.WriteLine("Количество чисел > 10: " + count);
        }

        static void Task55()
        {
            Console.WriteLine("\n=== Задание 55: Произведение всех чисел ===");
            int[] numbers = { 1, 2, 3, 4, 5 };
            int product = numbers.Aggregate(1, (acc, n) => acc * n);
            Console.WriteLine("Числа: " + string.Join(", ", numbers));
            Console.WriteLine("Произведение: " + product);
        }

        static void Task56()
        {
            Console.WriteLine("\n=== Задание 56: Медиана списка чисел ===");
            int[] numbers = { 7, 1, 3, 9, 5 };
            var sorted = numbers.OrderBy(n => n).ToList();
            double median;

            if (sorted.Count % 2 == 1)
            {
                median = sorted[sorted.Count / 2];
            }
            else
            {
                int mid1 = sorted[(sorted.Count / 2) - 1];
                int mid2 = sorted[sorted.Count / 2];
                median = (mid1 + mid2) / 2.0;
            }

            Console.WriteLine("Числа: " + string.Join(", ", numbers));
            Console.WriteLine("Отсортировано: " + string.Join(", ", sorted));
            Console.WriteLine("Медиана: " + median);
        }

        static void Task57()
        {
            Console.WriteLine("\n=== Задание 57: Есть ли числа > 100 ===");
            int[] numbers = { 5, 20, 99, 100, 101 };
            bool anyGreater100 = numbers.Any(n => n > 100);
            Console.WriteLine("Числа: " + string.Join(", ", numbers));
            Console.WriteLine("Есть ли число > 100: " + anyGreater100);
        }

        static void Task58()
        {
            Console.WriteLine("\n=== Задание 58: Факториал с помощью Aggregate ===");
            int n = 6;
            var range = Enumerable.Range(1, n);
            int factorial = range.Aggregate(1, (acc, k) => acc * k);
            Console.WriteLine("n = " + n);
            Console.WriteLine("Числа: " + string.Join(" * ", range));
            Console.WriteLine("Факториал n!: " + factorial);
        }

        static void Task59()
        {
            Console.WriteLine("\n=== Задание 59: Сумма квадратов нечетных чисел ===");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7 };
            int sumOfSquares = numbers
                .Where(n => n % 2 != 0)
                .Select(n => n * n)
                .Sum();
            Console.WriteLine("Числа: " + string.Join(", ", numbers));
            Console.WriteLine("Сумма квадратов нечетных чисел: " + sumOfSquares);
        }

        static void Task60()
        {
            Console.WriteLine("\n=== Задание 60: Стандартное отклонение ===");
            double[] numbers = { 10, 12, 23, 23, 16, 23, 21, 16 };
            double mean = numbers.Average();
            double variance = numbers
                .Select(x => Math.Pow(x - mean, 2))
                .Average();
            double stdDev = Math.Sqrt(variance);
            Console.WriteLine("Числа: " + string.Join(", ", numbers));
            Console.WriteLine("Среднее: " + mean);
            Console.WriteLine("Стандартное отклонение: " + Math.Round(stdDev, 3));
        }

        // ======================== КАТЕГОРИЯ 7: SET OPERATIONS (ОПЕРАЦИИ НАД МНОЖЕСТВАМИ) ========================

        static void Task61()
        {
            Console.WriteLine("\n=== Задание 61: Удаление дубликатов ===");
            int[] numbers = { 1, 2, 2, 3, 3, 3, 4 };
            var distinct = numbers.Distinct().ToList();
            Console.WriteLine("Исходный список: " + string.Join(", ", numbers));
            Console.WriteLine("Без дубликатов: " + string.Join(", ", distinct));
        }

        static void Task62()
        {
            Console.WriteLine("\n=== Задание 62: Объединение двух списков ===");
            int[] a = { 1, 2, 3 };
            int[] b = { 3, 4, 5 };
            var union = a.Union(b).ToList();
            Console.WriteLine("Список A: " + string.Join(", ", a));
            Console.WriteLine("Список B: " + string.Join(", ", b));
            Console.WriteLine("Объединение (Union): " + string.Join(", ", union));
        }

        static void Task63()
        {
            Console.WriteLine("\n=== Задание 63: Разница двух списков (A - B) ===");
            int[] a = { 1, 2, 3, 4, 5 };
            int[] b = { 3, 4, 6 };
            var except = a.Except(b).ToList();
            Console.WriteLine("Список A: " + string.Join(", ", a));
            Console.WriteLine("Список B: " + string.Join(", ", b));
            Console.WriteLine("Разница A - B (Except): " + string.Join(", ", except));
        }

        static void Task64()
        {
            Console.WriteLine("\n=== Задание 64: Пересечение двух списков ===");
            int[] a = { 1, 2, 3, 4 };
            int[] b = { 3, 4, 5, 6 };
            var intersect = a.Intersect(b).ToList();
            Console.WriteLine("Список A: " + string.Join(", ", a));
            Console.WriteLine("Список B: " + string.Join(", ", b));
            Console.WriteLine("Пересечение (Intersect): " + string.Join(", ", intersect));
        }

        static void Task65()
        {
            Console.WriteLine("\n=== Задание 65: Удаление дубликатов строк с учетом регистра ===");
            string[] words = { "apple", "Apple", "banana", "BANANA", "apple" };
            var distinct = words.Distinct().ToList();
            Console.WriteLine("Исходный список: " + string.Join(", ", words));
            Console.WriteLine("Без дубликатов (учитывая регистр): " + string.Join(", ", distinct));
        }

        static void Task66()
        {
            Console.WriteLine("\n=== Задание 66: Distinct с пользовательским компаратором (без учета регистра) ===");
            string[] words = { "apple", "Apple", "banana", "BANANA", "apple" };
            var distinctIgnoreCase = words.Distinct(new CaseInsensitiveComparer()).ToList();
            Console.WriteLine("Исходный список: " + string.Join(", ", words));
            Console.WriteLine("Без дубликатов (игнорируя регистр): " + string.Join(", ", distinctIgnoreCase));
        }

        static void Task67()
        {
            Console.WriteLine("\n=== Задание 67: Элементы, которые есть в обоих списках ===");
            int[] a = { 1, 2, 3, 4, 5 };
            int[] b = { 4, 5, 6, 7 };
            var inBoth = a.Intersect(b).ToList();
            Console.WriteLine("Список A: " + string.Join(", ", a));
            Console.WriteLine("Список B: " + string.Join(", ", b));
            Console.WriteLine("Элементы, которые есть в обоих: " + string.Join(", ", inBoth));
        }

        static void Task68()
        {
            Console.WriteLine("\n=== Задание 68: Симметрическая разность двух списков ===");
            int[] a = { 1, 2, 3, 4 };
            int[] b = { 3, 4, 5, 6 };
            var onlyA = a.Except(b);
            var onlyB = b.Except(a);
            var symmetricDiff = onlyA.Union(onlyB).ToList();
            Console.WriteLine("Список A: " + string.Join(", ", a));
            Console.WriteLine("Список B: " + string.Join(", ", b));
            Console.WriteLine("Симметрическая разность: " + string.Join(", ", symmetricDiff));
        }

        // ======================== КАТЕГОРИЯ 8: PARTITIONING (ПАРТИЦИОНИРОВАНИЕ) ========================

        static void Task69()
        {
            Console.WriteLine("\n=== Задание 69: Возьмите первые 3 элемента из списка [1,2,3,4,5] ===");
            int[] numbers = { 1, 2, 3, 4, 5 };
            var result = numbers.Take(3).ToList();
            Console.WriteLine("Исходный список: " + string.Join(", ", numbers));
            Console.WriteLine("Первые 3 элемента: " + string.Join(", ", result));
        }

        static void Task70()
        {
            Console.WriteLine("\n=== Задание 70: Пропустите первые 2 элемента и возьмите остальное ===");
            int[] numbers = { 1, 2, 3, 4, 5 };
            var result = numbers.Skip(2).ToList();
            Console.WriteLine("Исходный список: " + string.Join(", ", numbers));
            Console.WriteLine("После пропуска первых 2: " + string.Join(", ", result));
        }

        static void Task71()
        {
            Console.WriteLine("\n=== Задание 71: Найдите первый элемент, удовлетворяющий условию ===");
            int[] numbers = { 1, 3, 5, 7, 2, 4 };
            int firstEven = numbers.First(n => n % 2 == 0);
            Console.WriteLine("Исходный список: " + string.Join(", ", numbers));
            Console.WriteLine("Первый четный элемент: " + firstEven);
        }

        static void Task72()
        {
            Console.WriteLine("\n=== Задание 72: Найдите последний элемент списка ===");
            int[] numbers = { 1, 2, 3, 4, 5 };
            int last = numbers.Last();
            Console.WriteLine("Исходный список: " + string.Join(", ", numbers));
            Console.WriteLine("Последний элемент: " + last);
        }

        static void Task73()
        {
            Console.WriteLine("\n=== Задание 73: Реализуйте пагинацию: пропустите N элементов и возьмите M ===");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int N = 3; // пропустить
            int M = 4; // взять
            var result = numbers.Skip(N).Take(M).ToList();
            Console.WriteLine("Исходный список: " + string.Join(", ", numbers));
            Console.WriteLine($"Пагинация (Skip {N}, Take {M}): " + string.Join(", ", result));
        }

        static void Task74()
        {
            Console.WriteLine("\n=== Задание 74: Возьмите элементы, пока выполняется условие (TakeWhile) ===");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7 };
            var result = numbers.TakeWhile(n => n < 5).ToList();
            Console.WriteLine("Исходный список: " + string.Join(", ", numbers));
            Console.WriteLine("Элементы < 5: " + string.Join(", ", result));
        }

        static void Task75()
        {
            Console.WriteLine("\n=== Задание 75: Пропустите элементы, пока выполняется условие (SkipWhile) ===");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7 };
            var result = numbers.SkipWhile(n => n < 5).ToList();
            Console.WriteLine("Исходный список: " + string.Join(", ", numbers));
            Console.WriteLine("Элементы >= 5: " + string.Join(", ", result));
        }

        static void Task76()
        {
            Console.WriteLine("\n=== Задание 76: Возьмите последние 3 элемента из списка ===");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7 };
            var result = numbers.Reverse().Take(3).Reverse().ToList();
            Console.WriteLine("Исходный список: " + string.Join(", ", numbers));
            Console.WriteLine("Последние 3 элемента: " + string.Join(", ", result));
        }

        // ======================== КАТЕГОРИЯ 9: SELECTMANY (РАЗВОРАЧИВАНИЕ) ========================

        static void Task77()
        {
            Console.WriteLine("\n=== Задание 77: Разверните список списков в один список ===");
            List<List<int>> lists = new List<List<int>>
            {
                new List<int> { 1, 2, 3 },
                new List<int> { 4, 5 },
                new List<int> { 6, 7, 8 }
            };
            var result = lists.SelectMany(l => l).ToList();
            Console.WriteLine("Исходные списки: [ [1,2,3], [4,5], [6,7,8] ] ]");
            Console.WriteLine("Развернутый список: " + string.Join(", ", result));
        }

        static void Task78()
        {
            Console.WriteLine("\n=== Задание 78: Создайте декартово произведение двух коллекций ===");
            string[] colors = { "Red", "Green", "Blue" };
            string[] sizes = { "S", "M", "L" };
            var result = colors.SelectMany(c => sizes, (c, s) => $"{c} {s}").ToList();
            Console.WriteLine("Цвета: " + string.Join(", ", colors));
            Console.WriteLine("Размеры: " + string.Join(", ", sizes));
            Console.WriteLine("Декартово произведение: " + string.Join(", ", result));
        }

        static void Task79()
        {
            Console.WriteLine("\n=== Задание 79: Преобразуйте иерархическую структуру в плоский список ===");
            List<Person> people = new List<Person>
            {
                new Person { Name = "Иван", Age = 30 },
                new Person { Name = "Мария", Age = 25 },
                new Person { Name = "Петр", Age = 35 }
            };
            var result = people.SelectMany(p => new[] { p.Name, p.Age.ToString() }).ToList();
            Console.WriteLine("Иерархия: Люди с именами и возрастами");
            Console.WriteLine("Плоский список: " + string.Join(", ", result));
        }

        static void Task80()
        {
            Console.WriteLine("\n=== Задание 80: Используйте SelectMany для получения всех элементов из вложенных коллекций ===");
            List<List<string>> nested = new List<List<string>>
            {
                new List<string> { "Apple", "Banana" },
                new List<string> { "Cherry", "Date" },
                new List<string> { "Elderberry" }
            };
            var result = nested.SelectMany(l => l).ToList();
            Console.WriteLine("Вложенные коллекции: [ [Apple,Banana], [Cherry,Date], [Elderberry] ]");
            Console.WriteLine("Все элементы: " + string.Join(", ", result));
        }

        static void Task81()
        {
            Console.WriteLine("\n=== Задание 81: Создайте список всех комбинаций элементов из нескольких коллекций ===");
            string[] set1 = { "A", "B" };
            string[] set2 = { "1", "2" };
            string[] set3 = { "X", "Y" };
            var result = set1.SelectMany(a => set2, (a, b) => new { a, b })
                             .SelectMany(ab => set3, (ab, c) => $"{ab.a}{ab.b}{c}")
                             .ToList();
            Console.WriteLine("Наборы: [A,B], [1,2], [X,Y]");
            Console.WriteLine("Все комбинации: " + string.Join(", ", result));
        }

        static void Task82()
        {
            Console.WriteLine("\n=== Задание 82: Преобразуйте список строк, где каждая строка расчленяется на символы ===");
            string[] words = { "Hello", "World" };
            var result = words.SelectMany(w => w.ToCharArray()).ToList();
            Console.WriteLine("Строки: " + string.Join(", ", words));
            Console.WriteLine("Все символы: " + string.Join(", ", result));
        }

        static void Task83()
        {
            Console.WriteLine("\n=== Задание 83: Используйте SelectMany с индексом для сохранения информации о позиции ===");
            List<List<int>> lists = new List<List<int>>
            {
                new List<int> { 1, 2 },
                new List<int> { 3, 4, 5 }
            };
            var result = lists.SelectMany((l, index) => l.Select(num => new { ListIndex = index, Number = num })).ToList();
            Console.WriteLine("Вложенные списки: [ [1,2], [3,4,5] ]");
            Console.WriteLine("С позициями:");
            foreach (var item in result)
                Console.WriteLine($"List {item.ListIndex}: {item.Number}");
        }

        static void Task84()
        {
            Console.WriteLine("\n=== Задание 84: Объедините несколько коллекций в одну с использованием SelectMany ===");
            List<int> list1 = new List<int> { 1, 2 };
            List<int> list2 = new List<int> { 3, 4 };
            List<int> list3 = new List<int> { 5, 6 };
            var allLists = new List<List<int>> { list1, list2, list3 };
            var result = allLists.SelectMany(l => l).ToList();
            Console.WriteLine("Коллекции: [1,2], [3,4], [5,6]");
            Console.WriteLine("Объединенная коллекция: " + string.Join(", ", result));
        }

        // ======================== КАТЕГОРИЯ 10: QUANTIFIERS (ПРОВЕРКА УСЛОВИЙ) ========================

        static void Task85()
        {
            Console.WriteLine("\n=== Задание 85: Проверьте, содержит ли список хотя бы одно число больше 10 ===");
            int[] numbers = { 5, 8, 12, 7 };
            bool hasGreaterThan10 = numbers.Any(n => n > 10);
            Console.WriteLine("Список: " + string.Join(", ", numbers));
            Console.WriteLine("Содержит число > 10: " + hasGreaterThan10);
        }

        static void Task86()
        {
            Console.WriteLine("\n=== Задание 86: Проверьте, все ли элементы списка больше нуля ===");
            int[] numbers = { 1, 2, 3, 4 };
            bool allPositive = numbers.All(n => n > 0);
            Console.WriteLine("Список: " + string.Join(", ", numbers));
            Console.WriteLine("Все > 0: " + allPositive);
        }

        static void Task87()
        {
            Console.WriteLine("\n=== Задание 87: Проверьте, содержит ли список конкретное значение ===");
            int[] numbers = { 1, 2, 3, 4 };
            bool contains3 = numbers.Contains(3);
            Console.WriteLine("Список: " + string.Join(", ", numbers));
            Console.WriteLine("Содержит 3: " + contains3);
        }

        static void Task88()
        {
            Console.WriteLine("\n=== Задание 88: Проверьте, содержит ли список объект с определенными свойствами ===");
            List<Person> people = new List<Person>
            {
                new Person { Name = "Иван", Age = 25 },
                new Person { Name = "Мария", Age = 30 }
            };
            bool hasPersonOver25 = people.Any(p => p.Age > 25);
            Console.WriteLine("Люди: Иван-25, Мария-30");
            Console.WriteLine("Есть человек старше 25: " + hasPersonOver25);
        }

        static void Task89()
        {
            Console.WriteLine("\n=== Задание 89: Определите, является ли список пустым ===");
            List<int> emptyList = new List<int>();
            bool isEmpty = !emptyList.Any();
            Console.WriteLine("Список: []");
            Console.WriteLine("Пустой: " + isEmpty);
        }

        static void Task90()
        {
            Console.WriteLine("\n=== Задание 90: Проверьте, содержит ли коллекция ровно N элементов ===");
            int[] numbers = { 1, 2, 3 };
            int N = 3;
            bool hasExactlyN = numbers.Count() == N;
            Console.WriteLine("Список: " + string.Join(", ", numbers));
            Console.WriteLine($"Ровно {N} элементов: " + hasExactlyN);
        }

        // ======================== КАТЕГОРИЯ 11: CONCATENATION (ОБЪЕДИНЕНИЕ) ========================

        static void Task91()
        {
            Console.WriteLine("\n=== Задание 91: Объедините два массива [1,2,3] и [4,5,6] ===");
            int[] a = { 1, 2, 3 };
            int[] b = { 4, 5, 6 };
            var result = a.Concat(b).ToList();
            Console.WriteLine("Объединение: " + string.Join(", ", result));
        }

        static void Task92()
        {
            Console.WriteLine("\n=== Задание 92: Объедините несколько списков строк в один ===");
            List<string> list1 = new List<string> { "A", "B" };
            List<string> list2 = new List<string> { "C", "D" };
            List<string> list3 = new List<string> { "E" };
            var result = list1.Concat(list2).Concat(list3).ToList();
            Console.WriteLine("Объединение: " + string.Join(", ", result));
        }

        static void Task93()
        {
            Console.WriteLine("\n=== Задание 93: Объедините коллекции с различными типами элементов (с приведением типов) ===");
            List<int> ints = new List<int> { 1, 2 };
            List<double> doubles = new List<double> { 3.0, 4.0 };
            var result = ints.Select(i => (double)i).Concat(doubles).ToList();
            Console.WriteLine("Объединение: " + string.Join(", ", result));
        }

        static void Task94()
        {
            Console.WriteLine("\n=== Задание 94: Объедините отсортированные списки, сохраняя сортировку ===");
            int[] a = { 1, 3, 5 };
            int[] b = { 2, 4, 6 };
            var result = a.Concat(b).OrderBy(n => n).ToList();
            Console.WriteLine("Объединение с сортировкой: " + string.Join(", ", result));
        }

        // ======================== КАТЕГОРИЯ 12: CASTING (ПРИВЕДЕНИЕ ТИПОВ) ========================

        static void Task95()
        {
            Console.WriteLine("\n=== Задание 95: Приведите список объектов типа object к типу int ===");
            List<object> objects = new List<object> { 1, 2, 3 };
            var result = objects.Cast<int>().ToList();
            Console.WriteLine("Преобразованный список: " + string.Join(", ", result));
        }

        static void Task96()
        {
            Console.WriteLine("\n=== Задание 96: Отберите только элементы определенного типа из смешанного списка ===");
            List<object> mixed = new List<object> { 1, "two", 3, "four" };
            var ints = mixed.OfType<int>().ToList();
            Console.WriteLine("Только int: " + string.Join(", ", ints));
        }

        static void Task97()
        {
            Console.WriteLine("\n=== Задание 97: Используйте OfType для фильтрации элементов нужного типа из неоднородной коллекции ===");
            List<object> mixed = new List<object> { "hello", 42, "world", 100 };
            var strings = mixed.OfType<string>().ToList();
            Console.WriteLine("Только строки: " + string.Join(", ", strings));
        }

        static void Task98()
        {
            Console.WriteLine("\n=== Задание 98: Преобразуйте список значений в список другого типа безопасно ===");
            List<string> strings = new List<string> { "1", "2", "three", "4" };
            var ints = strings.Select(s => { int.TryParse(s, out int n); return n; }).Where(n => n != 0).ToList();
            Console.WriteLine("Преобразованные int: " + string.Join(", ", ints));
        }

        // ======================== КАТЕГОРИЯ 13: COMPLEX QUERIES (СЛОЖНЫЕ ЗАПРОСЫ) ========================

        static void Task99()
        {
            Console.WriteLine("\n=== Задание 99: Создайте сложный запрос: группировка -> фильтрация -> сортировка с вычисленными полями ===");
            List<Product> products = new List<Product>
            {
                new Product { Name = "A", Price = 100, Category = "Cat1" },
                new Product { Name = "B", Price = 200, Category = "Cat1" },
                new Product { Name = "C", Price = 50, Category = "Cat2" },
                new Product { Name = "D", Price = 150, Category = "Cat2" }
            };
            var result = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, AvgPrice = g.Average(p => p.Price) })
                .Where(g => g.AvgPrice > 100)
                .OrderBy(g => g.AvgPrice)
                .ToList();
            foreach (var group in result)
                Console.WriteLine($"{group.Category}: Avg {group.AvgPrice}");
        }

        static void Task100()
        {
            Console.WriteLine("\n=== Задание 100: Выполните многоэтапный запрос: соединение -> группировка -> агрегация -> сортировка ===");
            List<Employee> employees = new List<Employee>
            {
                new Employee { Name = "A", Salary = 100, DepartmentId = 1 },
                new Employee { Name = "B", Salary = 200, DepartmentId = 1 },
                new Employee { Name = "C", Salary = 50, DepartmentId = 2 }
            };
            List<Department> depts = new List<Department>
            {
                new Department { DepartmentId = 1, Name = "Dept1" },
                new Department { DepartmentId = 2, Name = "Dept2" }
            };
            var result = employees
                .Join(depts, e => e.DepartmentId, d => d.DepartmentId, (e, d) => new { e, DeptName = d.Name })
                .GroupBy(x => x.DeptName)
                .Select(g => new { Dept = g.Key, TotalSalary = g.Sum(x => x.e.Salary), Count = g.Count() })
                .OrderByDescending(g => g.TotalSalary)
                .ToList();
            foreach (var group in result)
                Console.WriteLine($"{group.Dept}: Total {group.TotalSalary}, Count {group.Count}");
        }
    }
}