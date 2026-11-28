using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class LibraryService
    {
        private List<Book> books = new List<Book>();
        private List<User> users = new List<User>();
        private Dictionary<User, List<Book>> borrowedBooks =
        new Dictionary<User, List<Book>>();
        private readonly string booksFile;
        private readonly string usersFile;

        public LibraryService(IWebHostEnvironment environment)
        {
            booksFile = Path.Combine(environment.ContentRootPath, "Books.csv");
            usersFile = Path.Combine(environment.ContentRootPath, "Users.csv");

            ReadBooks();
            ReadUsers();
        }

        // Read CSV line while handling commas inside quotation marks
        private string[] ParseCsvLine(string line)
        {
            List<string> values = new List<string>();
            bool insideQuotes = false;
            string value = "";

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (insideQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        value += '"';
                        i++;
                    }
                    else
                    {
                        insideQuotes = !insideQuotes;
                    }
                }
                else if (c == ',' && !insideQuotes)
                {
                    values.Add(value);
                    value = "";
                }
                else
                {
                    value += c;
                }
            }

            values.Add(value);
            return values.ToArray();
        }

        // Format values
        private string FormatCsv(string value)
        {
            if (value.Contains('"') || value.Contains(',') ||
                value.Contains('\n') || value.Contains('\r'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }

        // Load books from CSV
        public void ReadBooks()
        {
            books.Clear();

            if (File.Exists(booksFile))
            {
                foreach (string line in File.ReadAllLines(booksFile))
                {
                    string[] data = ParseCsvLine(line);

                    if (data.Length >= 4 && int.TryParse(data[0], out int id))
                    {
                        books.Add(new Book
                        {
                            Id = id,
                            Title = data[1],
                            Author = data[2],
                            ISBN = data[3]
                        });
                    }
                }
            }
        }

        // Load users from CSV
        public void ReadUsers()
        {
            users.Clear();

            if (File.Exists(usersFile))
            {
                foreach (string line in File.ReadAllLines(usersFile))
                {
                    string[] data = ParseCsvLine(line);

                    if (data.Length >= 3 && int.TryParse(data[0], out int id))
                    {
                        users.Add(new User
                        {
                            Id = id,
                            Name = data[1],
                            Email = data[2]
                        });
                    }
                }
            }
        }

        // Get books
        public List<Book> GetBooks()
        {
            return books;
        }

        // Get users
        public List<User> GetUsers()
        {
            return users;
        }

        // Add book
        public void AddBook(Book book)
        {
            book.Id = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;
            books.Add(book);
            SaveBooks();
        }

        // Edit book
        public void EditBook(Book updatedBook)
        {
            Book? book = books.FirstOrDefault(b => b.Id == updatedBook.Id);

            if (book != null)
            {
                book.Title = updatedBook.Title;
                book.Author = updatedBook.Author;
                book.ISBN = updatedBook.ISBN;
                SaveBooks();
            }
        }

        // Delete book
        public void DeleteBook(int id)
        {
            Book? book = books.FirstOrDefault(b => b.Id == id);

            if (book != null)
            {
                books.Remove(book);
                SaveBooks();
            }
        }

        // Add user
        public void AddUser(User user)
        {
            user.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
            users.Add(user);
            SaveUsers();
        }

        // Edit user
        public void EditUser(User updatedUser)
        {
            User? user = users.FirstOrDefault(u => u.Id == updatedUser.Id);

            if (user != null)
            {
                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;
                SaveUsers();
            }
        }

        // Delete user
        public void DeleteUser(int id)
        {
            User? user = users.FirstOrDefault(u => u.Id == id);

            if (user != null)
            {
                users.Remove(user);
                SaveUsers();
            }
        }

        // Save books to CSV
        public void SaveBooks()
        {
            File.WriteAllLines(booksFile, books.Select(b =>
                $"{b.Id},{FormatCsv(b.Title)},{FormatCsv(b.Author)},{FormatCsv(b.ISBN)}"));
        }

        // Save users to CSV
        public void SaveUsers()
        {
            File.WriteAllLines(usersFile, users.Select(u =>
                $"{u.Id},{FormatCsv(u.Name)},{FormatCsv(u.Email)}"));
        }
    
        // Borrow book for user
        public bool BorrowBook(int bookId, int userId)
                {
                   Book? book = books.FirstOrDefault(b => b.Id == bookId);
                  User? user = users.FirstOrDefault(u => u.Id == userId);

                  if (book == null || user == null)
                  {
                      return false;
                 }
        
                  if (!borrowedBooks.ContainsKey(user))
                 {
                      borrowedBooks[user] = new List<Book>();
                  }

                 borrowedBooks[user].Add(book);
                  books.Remove(book);

                  return true;
              }

         // Return borrowed book
        public bool ReturnBook(int userId, int bookId)
        {
            User? user = users.FirstOrDefault(u => u.Id == userId);

            if (user == null || !borrowedBooks.ContainsKey(user))
            {
                return false;
            }

            Book? book = borrowedBooks[user]
                .FirstOrDefault(b => b.Id == bookId);

            if (book == null)
            {
                return false;
            }

            borrowedBooks[user].Remove(book);
            books.Add(book);

            return true;
        }

        // Get all borrowed books
        public Dictionary<User, List<Book>> GetBorrowedBooks()
        {
            return borrowedBooks;
        }

        // Get borrowed books for one user
        public List<Book> GetBorrowedBooksForUser(int userId)
        {
            User? user = users.FirstOrDefault(u => u.Id == userId);

            if (user != null && borrowedBooks.ContainsKey(user))
            {
                return borrowedBooks[user];
            }

            return new List<Book>();
        }

    }
}
