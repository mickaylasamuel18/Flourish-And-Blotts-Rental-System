using System;
using System.Collections.Generic;

namespace FlourishAndBlotts
{
    class Program
    {
        // Simple data structures
        static List<Customer> customers = new List<Customer>();
        static List<Book> books = new List<Book>();
        static List<Book> currentRental = new List<Book>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- Flourish & Blotts ---");
                Console.WriteLine("1. Add New Customer");
                Console.WriteLine("2. Add New Book");
                Console.WriteLine("3. Rent Books");
                Console.WriteLine("4. Checkout");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option (1-5): ");

                string input = Console.ReadLine();
                int choice;

                if (!int.TryParse(input, out choice) || choice < 1 || choice > 5)
                {
                    Console.WriteLine("Invalid option. Please try again.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddCustomer();
                        break;
                    case 2:
                        AddBook();
                        break;
                    case 3:
                        RentBooks();
                        break;
                    case 4:
                        Checkout();
                        break;
                    case 5:
                        running = false;
                        Console.WriteLine("\nExiting system. Have a magical day!");
                        break;
                }
            }
        }

        static void AddCustomer()
        {
            Console.Write("\nEnter customer's full name: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Invalid: Name cannot be empty.");
                return;
            }

            Console.Write("Enter year of registration  ");
            string yearInput = Console.ReadLine();
            int year;

            if (!int.TryParse(yearInput, out year) || year < 1900 || year > DateTime.Now.Year)
            {
                Console.WriteLine("Invalid: Year must be between 1900 and current year.");
                return;
            }

            // Check if customer already exists
            foreach (Customer c in customers)
            {
                if (c.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && c.YearRegistered == year)
                {
                    Console.WriteLine("Invalid: Customer already exists.");
                    return;
                }
            }

            customers.Add(new Customer(name, year));
            Console.WriteLine($"\nSuccess: Customer '{name}' added.");
        }

        static void AddBook()
        {
            Console.Write("\nEnter book title: ");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Error: Title cannot be empty.");
                return;
            }

            Console.WriteLine("\nSelect book category:");
            Console.WriteLine("1. Spell Tome (40 Galleons)");
            Console.WriteLine("2. Enchanted Scroll (25 Galleons)");
            Console.WriteLine("3. Magical Novel (25 Galleons)");
            Console.Write("Enter category (1-3): ");

            string categoryInput = Console.ReadLine();
            int category;

            if (!int.TryParse(categoryInput, out category) || category < 1 || category > 3)
            {
                Console.WriteLine("Error: Invalid category.");
                return;
            }

            int price = 0;
            string categoryName = "";

            if (category == 1)
            {
                price = 40;
                categoryName = "Spell Tome";
            }
            else if (category == 2)
            {
                price = 25;
                categoryName = "Enchanted Scroll";
            }
            else if (category == 3)
            {
                price = 25;
                categoryName = "Magical Novel";
            }

            // Check if book already exists
            foreach (Book b in books)
            {
                if (b.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Error: Book already exists.");
                    return;
                }
            }

            books.Add(new Book(title, categoryName, price));
            Console.WriteLine($"\nSuccess: Book '{title}' added.");
        }

        static void RentBooks()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("\nError: No customers available.");
                return;
            }

            if (books.Count == 0)
            {
                Console.WriteLine("\nError: No books available.");
                return;
            }

            // List customers
            Console.WriteLine("\n--- Customers ---");
            for (int i = 0; i < customers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {customers[i].Name} (Registered: {customers[i].YearRegistered})");
            }

            Console.Write("\nSelect customer (number): ");
            string customerInput = Console.ReadLine();
            int customerIndex;

            if (!int.TryParse(customerInput, out customerIndex) || customerIndex < 1 || customerIndex > customers.Count)
            {
                Console.WriteLine("Error: Invalid customer selection.");
                return;
            }

            Customer customer = customers[customerIndex - 1];

            // Rent books
            currentRental.Clear();
            while (true)
            {
                Console.WriteLine("\n--- Available Books ---");
                for (int i = 0; i < books.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {books[i].Title} ({books[i].Category}) - {books[i].Price} Galleons");
                }

                Console.Write("\nSelect book to rent (0 to finish): ");
                string bookInput = Console.ReadLine();
                int bookIndex;

                if (!int.TryParse(bookInput, out bookIndex))
                {
                    Console.WriteLine("Error: Invalid input.");
                    continue;
                }

                if (bookIndex == 0) break;

                if (bookIndex < 1 || bookIndex > books.Count)
                {
                    Console.WriteLine("Error: Invalid book selection.");
                    continue;
                }

                Book selectedBook = books[bookIndex - 1];
                currentRental.Add(selectedBook);
                Console.WriteLine($"\nAdded '{selectedBook.Title}' to rental.");
            }
        }

        static void Checkout()
        {
            if (currentRental.Count == 0)
            {
                Console.WriteLine("\nError: No books in current rental.");
                return;
            }

            // List customers
            Console.WriteLine("\n--- Customers ---");
            for (int i = 0; i < customers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {customers[i].Name}");
            }

            Console.Write("\nSelect customer (number): ");
            string customerInput = Console.ReadLine();
            int customerIndex;

            if (!int.TryParse(customerInput, out customerIndex) || customerIndex < 1 || customerIndex > customers.Count)
            {
                Console.WriteLine("Error: Invalid customer selection.");
                return;
            }

            Customer customer = customers[customerIndex - 1];

            // Calculate subtotal
            decimal subtotal = 0;
            foreach (Book book in currentRental)
            {
                subtotal += book.Price;
            }

            // Calculate discount
            int yearsRegistered = DateTime.Now.Year - customer.YearRegistered;
            decimal discountRate = GetDiscountRate(yearsRegistered);
            decimal discountAmount = subtotal * discountRate;
            decimal total = subtotal - discountAmount;

            // Update customer stats
            customer.BooksRented += currentRental.Count;
            customer.GalleonsSpent += total;

            // Calculate rewards
            int freeRentals = GetFreeRentals(customer.BooksRented);
            string magicalBonus = GetMagicalBonus(yearsRegistered, customer.BooksRented);

            // Apply monthly coupon limit
            int currentMonth = DateTime.Now.Month;
            if (customer.LastCouponMonth == currentMonth)
            {
                freeRentals = 0;
            }
            else if (freeRentals > 0)
            {
                customer.LastCouponMonth = currentMonth;
            }

            // Display receipt
            Console.WriteLine("\n--- Flourish & Blotts Receipt ---");
            Console.WriteLine($"Customer: {customer.Name}");
            Console.WriteLine($"Registered Since: {customer.YearRegistered}");
            Console.WriteLine($"Total Rentals: {customer.BooksRented}");
            Console.WriteLine("\nBooks Rented:");

            foreach (Book book in currentRental)
            {
                Console.WriteLine($"- {book.Title} ({book.Category}): {book.Price} Galleons");
            }

            Console.WriteLine($"\nSubtotal: {subtotal} Galleons");
            Console.WriteLine($"Discount ({discountRate * 100}%): -{discountAmount} Galleons");
            Console.WriteLine($"Total: {total} Galleons");

            if (freeRentals > 0)
            {
                Console.WriteLine($"\nCoupon Earned: {freeRentals} free rental(s) next visit!");
            }

            if (!magicalBonus.Equals("No bonus books earned this time."))
            {
                Console.WriteLine($"\nMagical Bonus: {magicalBonus} from Room of Requirement!");
            }

            Console.WriteLine("\nThank you for shopping at Flourish & Blotts!");
            currentRental.Clear();
        }

        static decimal GetDiscountRate(int yearsRegistered)
        {
            if (yearsRegistered >= 15) return 0.35m;
            if (yearsRegistered >= 10) return 0.20m;
            if (yearsRegistered >= 5) return 0.10m;
            return 0.05m;
        }

        static int GetFreeRentals(int totalRentals)
        {
            if (totalRentals >= 75) return 8;
            if (totalRentals >= 50) return 4;
            if (totalRentals >= 25) return 2;
            if (totalRentals >= 10) return 1;
            return 0;
        }

        static string GetMagicalBonus(int yearsRegistered, int totalRentals)
        {
            if (yearsRegistered >= 15 && totalRentals >= 75)
                return "5 Bronze + 2 Silver + 1 Gold Tier Book";
            if (yearsRegistered >= 10 && totalRentals >= 50)
                return "3 Bronze + 1 Silver Tier Book";
            if (yearsRegistered >= 5 && totalRentals >= 25)
                return "1 Bronze Tier Book";
            return "No bonus books earned this time.";
        }
    }

    class Customer
    {
        public string Name { get; set; }
        public int YearRegistered { get; set; }
        public int BooksRented { get; set; }
        public decimal GalleonsSpent { get; set; }
        public int LastCouponMonth { get; set; }

        public Customer(string name, int yearRegistered)
        {
            Name = name;
            YearRegistered = yearRegistered;
            BooksRented = 0;
            GalleonsSpent = 0;
            LastCouponMonth = 0;
        }
    }

    class Book
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }

        public Book(string title, string category, decimal price)
        {
            Title = title;
            Category = category;
            Price = price;
        }
    }
}