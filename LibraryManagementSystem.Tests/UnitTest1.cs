using System;
using System.IO;
using Xunit;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;

namespace LibraryManagementSystem.Tests
{
    public class UnitTest1
    {
        //Add Book
        [Fact]
        public void AddBook_ShouldAddBookToList()
        {
            //Arrange
            using var test = new TestContext();

            var book = new Book
            {
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "123456789"
            };

            //Act
            test.Service.AddBook(book);

            //Assert
            Assert.Single(test.Service.GetBooks());
            Assert.Equal("Wrong Book", test.Service.GetBooks()[0].Title);
        }

        //Edit Book
        [Fact]
        public void EditBook_ShouldUpdateBookInformation()
        {
            //Arrange
            using var test = new TestContext();

            var book = new Book
            {
                Title = "Original Book",
                Author = "Original Author",
                ISBN = "111111"
            };

            test.Service.AddBook(book);

            var updatedBook = new Book
            {
                Id = book.Id,
                Title = "Updated Book",
                Author = "Updated Author",
                ISBN = "222222"
            };

            //Act
            test.Service.EditBook(updatedBook);

            //Assert
            Assert.Equal("Updated Book", test.Service.GetBooks()[0].Title);
            Assert.Equal("Updated Author", test.Service.GetBooks()[0].Author);
            Assert.Equal("222222", test.Service.GetBooks()[0].ISBN);
        }

        //Delete Book
        [Fact]
        public void DeleteBook_ShouldRemoveBookFromList()
        {
            //Arrange
            using var test = new TestContext();

            var book = new Book
            {
                Title = "Book to Delete",
                Author = "Test Author",
                ISBN = "333333"
            };

            test.Service.AddBook(book);

            //Act
            test.Service.DeleteBook(book.Id);

            //Assert
            Assert.Empty(test.Service.GetBooks());
        }

        //Read Books
        [Fact]
        public void ReadBooks_ShouldLoadBooksFromCSV()
        {
            //Arrange
            using var test = new TestContext();

            File.WriteAllText(
                Path.Combine(test.Folder, "Books.csv"),
                "1,Test Book,Test Author,123456789"
            );

            //Act
            test.Service.ReadBooks();

            //Assert
            Assert.Single(test.Service.GetBooks());
            Assert.Equal("Test Book", test.Service.GetBooks()[0].Title);
            Assert.Equal(1, test.Service.GetBooks()[0].Id);
        }

        //Add User
        [Fact]
        public void AddUser_ShouldAddUserToList()
        {
            //Arrange
            using var test = new TestContext();

            var user = new User
            {
                Name = "Test User",
                Email = "test@example.com"
            };

            //Act
            test.Service.AddUser(user);

            //Assert
            Assert.Single(test.Service.GetUsers());
            Assert.Equal("Test User", test.Service.GetUsers()[0].Name);
            Assert.Equal("test@example.com", test.Service.GetUsers()[0].Email);
        }

        //Edit User
        [Fact]
        public void EditUser_ShouldUpdateUserInformation()
        {
            //Arrange
            using var test = new TestContext();

            var user = new User
            {
                Name = "Original User",
                Email = "original@example.com"
            };

            test.Service.AddUser(user);

            var updatedUser = new User
            {
                Id = user.Id,
                Name = "Updated User",
                Email = "updated@example.com"
            };

            //Act
            test.Service.EditUser(updatedUser);

            //Assert
            Assert.Equal("Updated User", test.Service.GetUsers()[0].Name);
            Assert.Equal("updated@example.com", test.Service.GetUsers()[0].Email);
        }

        //Delete User
        [Fact]
        public void DeleteUser_ShouldRemoveUserFromList()
        {
            //Arrange
            using var test = new TestContext();

            var user = new User
            {
                Name = "User to Delete",
                Email = "delete@example.com"
            };

            test.Service.AddUser(user);

            //Act
            test.Service.DeleteUser(user.Id);

            //Assert
            Assert.Empty(test.Service.GetUsers());
        }

        //Read Users
        [Fact]
        public void ReadUsers_ShouldLoadUsersFromCSV()
        {
            //Arrange
            using var test = new TestContext();

            File.WriteAllText(
                Path.Combine(test.Folder, "Users.csv"),
                "1,Test User,test@example.com"
            );

            //Act
            test.Service.ReadUsers();

            //Assert
            Assert.Single(test.Service.GetUsers());
            Assert.Equal("Test User", test.Service.GetUsers()[0].Name);
            Assert.Equal(1, test.Service.GetUsers()[0].Id);
        }

        //Borrow Book
        [Fact]
        public void BorrowBook_ShouldMoveBookToBorrowedList()
        {
            //Arrange
            using var test = new TestContext();

            var book = new Book
            {
                Title = "Borrowed Book",
                Author = "Test Author",
                ISBN = "444444"
            };

            var user = new User
            {
                Name = "Test User",
                Email = "test@example.com"
            };

            test.Service.AddBook(book);
            test.Service.AddUser(user);

            //Act
            bool result = test.Service.BorrowBook(book.Id, user.Id);

            //Assert
            Assert.True(result);
            Assert.Empty(test.Service.GetBooks());
            Assert.Single(test.Service.GetBorrowedBooksForUser(user.Id));
        }

        //Return Book
        [Fact]
        public void ReturnBook_ShouldReturnBookToAvailableList()
        {
            //Arrange
            using var test = new TestContext();

            var book = new Book
            {
                Title = "Returned Book",
                Author = "Test Author",
                ISBN = "555555"
            };

            var user = new User
            {
                Name = "Test User",
                Email = "test@example.com"
            };

            test.Service.AddBook(book);
            test.Service.AddUser(user);

            test.Service.BorrowBook(book.Id, user.Id);

            //Act
            bool result = test.Service.ReturnBook(user.Id, book.Id);

            //Assert
            Assert.True(result);
            Assert.Single(test.Service.GetBooks());
            Assert.Empty(test.Service.GetBorrowedBooksForUser(user.Id));
        }
    }

    //Test Environment
    public class TestWebHostEnvironment : IWebHostEnvironment
    {
        public TestWebHostEnvironment(string path)
        {
            ContentRootPath = path;
            WebRootPath = path;
            ApplicationName = "LibraryManagementSystem.Tests";
            EnvironmentName = "Development";

            WebRootFileProvider = new NullFileProvider();
            ContentRootFileProvider = new NullFileProvider();
        }

        public string ApplicationName { get; set; } = "";
        public string EnvironmentName { get; set; } = "";
        public string WebRootPath { get; set; } = "";
        public IFileProvider WebRootFileProvider { get; set; }
        public string ContentRootPath { get; set; } = "";
        public IFileProvider ContentRootFileProvider { get; set; }
    }

    //Creates separate temporary folder for every test
    public class TestContext : IDisposable
    {
        public string Folder { get; }
        public LibraryService Service { get; }

        public TestContext()
        {
            Folder = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString()
            );

            Directory.CreateDirectory(Folder);

            var environment = new TestWebHostEnvironment(Folder);
            Service = new LibraryService(environment);
        }

        public void Dispose()
        {
            if (Directory.Exists(Folder))
            {
                Directory.Delete(Folder, true);
            }
        }
    }
}
