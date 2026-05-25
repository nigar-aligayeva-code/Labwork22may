using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Minish.Models;

namespace Minish.Repositories
{
    public class BookRepository
    {
        private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Books.json");

        public List<Book> GetAll()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return new List<Book>();
                }

                string jsonString = File.ReadAllText(_filePath);

                if (string.IsNullOrWhiteSpace(jsonString))
                {
                    return new List<Book>();
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var books = JsonSerializer.Deserialize<List<Book>>(jsonString, options);
                return books ?? new List<Book>();
            }
            catch (Exception)
            {
                return new List<Book>();
            }
        }

        public void Save(List<Book> books)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string jsonString = JsonSerializer.Serialize(books, options);
                File.WriteAllText(_filePath, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nFile Write Error: {ex.Message}");
            }
        }
    }
}