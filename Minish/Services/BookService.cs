using System;
using System.Collections.Generic;
using System.Linq;
using Minish.Models;
using Minish.Enums;
using Minish.Repositories;

namespace Minish.Services
{
    public class BookService
    {
        private readonly BookRepository _repository;
        private List<Book> _books;

        public BookService()
        {
            _repository = new BookRepository();
            _books = _repository.GetAll();
        }

        // 1) Add Book
        public void AddBook(string name, string author, int stock, decimal price, MainCategory mainCat, SubCategory subCat)
        {
            if (_books.Any(b => b.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("\nError: A book with the same name already exists!");
                return;
            }

            if (stock < 0)
            {
                Console.WriteLine("\nError: Stock cannot be negative!");
                return;
            }

            Book newBook = new Book
            {
                Name = name,
                Author = author,
                Stock = stock,
                Price = price,
                MainCat = mainCat,
                SubCat = subCat,
                CreatedAt = DateTime.Now,
                SalesCount = 0
            };

            _books.Add(newBook);
            _repository.Save(_books);
            Console.WriteLine($"\nBook successfully added to World of Books system! ID: {newBook.Id}");
        }

        // 2) Remove Book (Sığortalanmış Versiya)
        public void RemoveBook(string id)
        {
            var book = _books.FirstOrDefault(b => b.Id.Trim().Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));
            if (book == null)
            {
                Console.WriteLine("\nError: Book not found!");
                return;
            }

            _books.Remove(book);
            _repository.Save(_books);
            Console.WriteLine("\nBook successfully removed from store!");
        }

        // 3) Get Book By Id (Sığortalanmış Versiya)
        public void GetBookById(string id)
        {
            var book = _books.FirstOrDefault(b => b.Id.Trim().Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));
            if (book == null)
            {
                Console.WriteLine("\nError: Book not found!");
                return;
            }
            Console.WriteLine("\n--- Book Details ---");
            book.PrintInfo();
        }

        // 4) Show All Books
        public void ShowAllBooks()
        {
            // Hər dəfə siyahıya baxanda fayldan ən son məlumatı çəkirik ki, sinxron qalsın
            _books = _repository.GetAll();

            if (_books.Count == 0)
            {
                Console.WriteLine("\nNo books found in the store.");
                return;
            }
            Console.WriteLine("\n--- All Store Inventory ---");
            foreach (var book in _books)
            {
                book.PrintInfo();
            }
        }

        // 5) Borrow Book (Sığortalanmış Versiya)
        public void BorrowBook(string id)
        {
            _books = _repository.GetAll(); // Ən son datanı yüklə
            var book = _books.FirstOrDefault(b => b.Id.Trim().Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));

            if (book == null)
            {
                Console.WriteLine("\nError: Book not found!");
                return;
            }

            if (book.Stock > 0)
            {
                book.Stock--;
                if (book.Stock == 0)
                {
                    book.Status = BookStatus.Borrowed;
                }
                book.SalesCount++;
                _repository.Save(_books);
                Console.WriteLine($"\nSuccess: '{book.Name}' has been borrowed!");
            }
            else
            {
                Console.WriteLine("\nError: This book is Out of Stock!");
            }
        }

        // 6) Return Book (Sığortalanmış Versiya)
        public void ReturnBook(string id)
        {
            _books = _repository.GetAll(); // Ən son datanı yüklə
            var book = _books.FirstOrDefault(b => b.Id.Trim().Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));

            if (book == null)
            {
                Console.WriteLine("\nError: Book not found!");
                return;
            }

            book.Stock++;
            book.Status = BookStatus.Available;
            _repository.Save(_books);
            Console.WriteLine($"\nSuccess: '{book.Name}' has been returned to inventory!");
        }

        // --- DISCOVER & OFFERS METODLARI ---
        public void ShowNewBooks()
        {
            _books = _repository.GetAll();
            var newBooks = _books.Where(b => b.CreatedAt >= DateTime.Now.AddDays(-30)).ToList();
            PrintList("--- Discover: New Books ---", newBooks);
        }

        public void ShowTrendingNow()
        {
            _books = _repository.GetAll();
            var trending = _books.OrderByDescending(b => b.SalesCount).ThenBy(b => b.Name).Take(5).ToList();
            PrintList("--- Discover: Trending Now ---", trending);
        }

        public void ShowBooksUnderFourPounds()
        {
            _books = _repository.GetAll();
            var cheapBooks = _books.Where(b => b.Price < 4.00m).ToList();
            PrintList("--- Offers: Books Under £4 ---", cheapBooks);
        }

        private void PrintList(string title, List<Book> list)
        {
            Console.WriteLine($"\n{title}");
            if (list.Count == 0)
            {
                Console.WriteLine("No books found in this section.");
                return;
            }
            foreach (var book in list)
            {
                book.PrintInfo();
            }
        }
    }
}