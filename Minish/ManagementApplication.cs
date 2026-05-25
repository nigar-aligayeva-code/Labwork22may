using System;
using Minish.Services;
using Minish.Enums;

namespace Minish
{
    public class ManagementApplication
    {
        private readonly BookService _bookService;

        public ManagementApplication()
        {
            _bookService = new BookService();
        }

        public void Run()
        {
            bool isRunning = true;
            string errorMessage = "";

            while (isRunning)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=================================================");
                Console.WriteLine("         WELCOME TO WORLD OF BOOKS STORE         ");
                Console.WriteLine("=================================================");
                Console.ResetColor();

                Console.WriteLine("\n[ DISCOVER ]");
                Console.WriteLine(" 1. New Books");
                Console.WriteLine(" 2. Trending Now");

                Console.WriteLine("\n[ OFFERS ]");
                Console.WriteLine(" 3. Books Under £4");

                Console.WriteLine("\n[ CORE MANAGEMENT ]");
                Console.WriteLine(" 4. Add New Book to Store");
                Console.WriteLine(" 5. Remove Book from Store");
                Console.WriteLine(" 6. Show All Inventory");
                Console.WriteLine(" 7. Borrow Book");
                Console.WriteLine(" 8. Return Book");
                Console.WriteLine(" 9. Exit Store");
                Console.WriteLine("=================================================");

                if (!string.IsNullOrEmpty(errorMessage))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(errorMessage);
                    Console.ResetColor();
                    errorMessage = "";
                }

                Console.Write("Please make a choice (1-9): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        _bookService.ShowNewBooks();
                        Console.WriteLine("\nPress any key to return to Main Menu...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();
                        _bookService.ShowTrendingNow();
                        Console.WriteLine("\nPress any key to return to Main Menu...");
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.Clear();
                        _bookService.ShowBooksUnderFourPounds();
                        Console.WriteLine("\nPress any key to return to Main Menu...");
                        Console.ReadKey();
                        break;

                    case "4":
                        AddNewBookWorkflow();
                        break;

                    case "5":
                        Console.Clear();
                        Console.WriteLine("=== Remove Book ===");
                        Console.Write("Enter Book ID to remove: ");
                        _bookService.RemoveBook(Console.ReadLine());
                        Console.WriteLine("\nPress any key to return to Main Menu...");
                        Console.ReadKey();
                        break;

                    case "6":
                        Console.Clear();
                        _bookService.ShowAllBooks();
                        Console.WriteLine("\nPress any key to return to Main Menu...");
                        Console.ReadKey();
                        break;

                    case "7":
                        Console.Clear();
                        Console.WriteLine("=== Borrow Book ===");
                        Console.Write("Enter Book ID to borrow: ");
                        _bookService.BorrowBook(Console.ReadLine());
                        Console.WriteLine("\nPress any key to return to Main Menu...");
                        Console.ReadKey();
                        break;

                    case "8":
                        Console.Clear();
                        Console.WriteLine("=== Return Book ===");
                        Console.Write("Enter Book ID to return: ");
                        _repositoryReturnWorkflow();
                        break;

                    case "9":
                        isRunning = false;
                        Console.Clear();
                        Console.WriteLine("Thank you for shopping with World of Books! Goodbye.");
                        break;

                    default:
                        errorMessage = "Error: Please select a valid number between 1 and 9!";
                        break;
                }
            }
        }

        private void _repositoryReturnWorkflow()
        {
            Console.Write("Enter Book ID to return: ");
            _bookService.ReturnBook(Console.ReadLine());
            Console.WriteLine("\nPress any key to return to Main Menu...");
            Console.ReadKey();
        }

        private void AddNewBookWorkflow()
        {
            Console.Clear();
            Console.WriteLine("=== Add New Item to Store ===");
            Console.Write("Enter book name: ");
            string name = Console.ReadLine();

            Console.Write("Enter author: ");
            string author = Console.ReadLine();

            Console.Write("Enter stock count: ");
            if (!int.TryParse(Console.ReadLine(), out int stock))
            {
                Console.WriteLine("\nInvalid stock number! Operation canceled. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter book price (£): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                Console.WriteLine("\nInvalid price format! Operation canceled. Press any key...");
                Console.ReadKey();
                return;
            }

            // MAIN DEPARTMENT
            Console.Clear();
            Console.WriteLine("=== World of Books - Main Navigation ===");
            Console.WriteLine("1. Fiction Books");
            Console.WriteLine("2. Non-Fiction Books");
            Console.WriteLine("3. Children's Books");
            Console.WriteLine("4. Rare Books");
            Console.WriteLine("========================================");
            Console.Write("Select Main Department (1-4): ");

            if (!int.TryParse(Console.ReadLine(), out int mainChoice) || mainChoice < 1 || mainChoice > 4)
            {
                Console.WriteLine("\nInvalid department choice! Operation canceled. Press any key...");
                Console.ReadKey();
                return;
            }
            MainCategory selectedMain = (MainCategory)mainChoice;

            // SUB-CATEGORY
            Console.Clear();
            Console.WriteLine($"=== World of Books - Shop By {selectedMain} ===");
            SubCategory selectedSub = SubCategory.Fantasy;

            if (selectedMain == MainCategory.Fiction)
            {
                Console.WriteLine("1. Fantasy\n2. Romance\n3. Adventure\n4. Crime & Mystery");
                Console.Write("\nSelect Sub-Category (1-4): ");
                int.TryParse(Console.ReadLine(), out int subId);
                selectedSub = subId switch { 1 => SubCategory.Fantasy, 2 => SubCategory.Romance, 3 => SubCategory.Adventure, _ => SubCategory.CrimeAndMystery };
            }
            else if (selectedMain == MainCategory.NonFiction)
            {
                Console.WriteLine("1. Biography\n2. History\n3. Technology\n4. Business & Finance");
                Console.Write("\nSelect Sub-Category (1-4): ");
                int.TryParse(Console.ReadLine(), out int subId);
                selectedSub = subId switch { 1 => SubCategory.Biography, 2 => SubCategory.History, 3 => SubCategory.Technology, _ => SubCategory.BusinessAndFinance };
            }
            else if (selectedMain == MainCategory.ChildrensBooks)
            {
                Console.WriteLine("1. Children's Fiction\n2. Activity Books");
                Console.Write("\nSelect Sub-Category (1-2): ");
                int.TryParse(Console.ReadLine(), out int subId);
                selectedSub = subId == 1 ? SubCategory.ChildrensFiction : SubCategory.ActivityBooks;
            }
            else if (selectedMain == MainCategory.RareBooks)
            {
                Console.WriteLine("1. First Editions\n2. Signed Copies");
                Console.Write("\nSelect Sub-Category (1-2): ");
                int.TryParse(Console.ReadLine(), out int subId);
                selectedSub = subId == 1 ? SubCategory.FirstEditions : SubCategory.SignedCopies;
            }

            _bookService.AddBook(name, author, stock, price, selectedMain, selectedSub);

            Console.WriteLine("\nPress any key to return to Main Menu...");
            Console.ReadKey();
        }
    }
}