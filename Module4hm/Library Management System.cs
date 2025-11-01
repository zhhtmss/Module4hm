using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module4hm
{
    namespace Books
    {
        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public string Genre { get; set; }
            public string ISBN { get; set; }
            public bool IsAvailable { get; set; } = true;

            public Book(string title, string author, string genre, string isbn)
            {
                Title = title;
                Author = author;
                Genre = genre;
                ISBN = isbn;
            }
            public override string ToString()
            {
                string status = IsAvailable ? "Available" : "Borrowed";
                return $"'{Title}' by {Author} ({Genre}) [{status}]";
            }
        }
        public class BookCollection
        {
            private List<Book> books = new List<Book>();

            public void AddBook(Book book)
            {
                books.Add(book);
            }
            public Book FindBook(string title)
            {
                return books.Find(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            }

            public List<Book> GetAllBooks()
            {
                return books;
            }

            public List<Book> GetAvailableBooks()
            {
                return books.FindAll(b => b.IsAvailable);
            }
        }
    }
    namespace Members
    {
        public class Member
        {
            public string Name { get; set; }
            public string TicketNumber { get; set; }
            public List<string> BorrowedBooks { get; set; } = new List<string>();
            public Member(string name, string ticketNumber)
            {
                Name = name;
                TicketNumber = ticketNumber;
            }
            public override string ToString()
            {
                return $"{Name} (Ticket: {TicketNumber}) - Borrowed Books: {string.Join(", ", BorrowedBooks)}";
            }
        }
        public class MemberCollection
        {
            private List<Member> members = new List<Member>();
            public void AddMember(Member member)
            {
                members.Add(member);
            }
            public Member FindMember(string ticketNumber)
            {
                return members.Find(m => m.TicketNumber == ticketNumber);
            }
        }
    }
    namespace Operations
    {
        using Module4hm.Books;
        using Module4hm.Members;
        public class LibraryOperations
        {
            private BookCollection books;
            private MemberCollection members;

            public LibraryOperations(BookCollection bookCollection, MemberCollection memberCollection)
            {
                books = bookCollection;
                members = memberCollection;
            }

            public bool BorrowBook(string ticketNumber, string bookTitle)
            {
                Member member = members.FindMember(ticketNumber);
                Book book = books.FindBook(bookTitle);

                if (member == null || book == null || !book.IsAvailable)
                    return false;

                book.IsAvailable = false;
                member.BorrowedBooks.Add(bookTitle);
                return true;
            }

            public bool ReturnBook(string ticketNumber, string bookTitle)
            {
                Member member = members.FindMember(ticketNumber);
                Book book = books.FindBook(bookTitle);

                if (member == null || book == null || book.IsAvailable)
                    return false;

                if (!member.BorrowedBooks.Contains(bookTitle))
                    return false;

                book.IsAvailable = true;
                member.BorrowedBooks.Remove(bookTitle);
                return true;
            }
        }
    }
    public class LibraryApp
    {
        private Books.BookCollection books = new Books.BookCollection();
        private Members.MemberCollection members = new Members.MemberCollection();
        private Operations.LibraryOperations operations;
        private Dictionary<string, Action> menuActions;

        public LibraryApp()
        {
            operations = new Operations.LibraryOperations(books, members);
            InitializeSampleData();

            menuActions = new Dictionary<string, Action>
            {
                { "1", ShowAllBooks },
                { "2", ShowAvailableBooks },
                { "3", BorrowBook },
                { "4", ReturnBook },
                { "5", () => Environment.Exit(0) }
            };
        }

        private void InitializeSampleData()
        {
            books.AddBook(new Books.Book("1984", "George Orwell", "Dystopian", "978-0451524935"));
            books.AddBook(new Books.Book("Harry Potter and the Philosopher's Stone", "J.K. Rowling", "Fantasy", "978-0439708180"));
            books.AddBook(new Books.Book("The Lord of the Rings", "J.R.R. Tolkien", "Fantasy", "978-0544003415"));
            books.AddBook(new Books.Book("To Kill a Mockingbird", "Harper Lee", "Fiction", "978-0061120084"));

            members.AddMember(new Members.Member("John Smith", "T001"));
            members.AddMember(new Members.Member("Emma Johnson", "T002"));
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n=== Library Management System ===");
                Console.WriteLine("1. Show all books");
                Console.WriteLine("2. Show available books");
                Console.WriteLine("3. Borrow a book");
                Console.WriteLine("4. Return a book");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                if (menuActions.ContainsKey(choice))
                {
                    menuActions[choice]();
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }

        private void ShowAllBooks()
        {
            Console.WriteLine("\n=== All Books ===");
            var allBooks = books.GetAllBooks();
            if (allBooks.Count == 0)
            {
                Console.WriteLine("No books found.");
            }
            else
            {
                foreach (var book in allBooks)
                {
                    Console.WriteLine(book);
                }
            }
        }

        private void ShowAvailableBooks()
        {
            Console.WriteLine("\n=== Available Books ===");
            var availableBooks = books.GetAvailableBooks();
            if (availableBooks.Count == 0)
            {
                Console.WriteLine("No available books.");
            }
            else
            {
                foreach (var book in availableBooks)
                {
                    Console.WriteLine(book);
                }
            }
        }

        private void BorrowBook()
        {
            Console.Write("Enter ticket number: ");
            string ticketNumber = Console.ReadLine();

            Console.Write("Enter book title: ");
            string bookTitle = Console.ReadLine();

            if (operations.BorrowBook(ticketNumber, bookTitle))
            {
                Console.WriteLine("Book borrowed successfully!");
            }
            else
            {
                Console.WriteLine("Error: Could not borrow the book.");
            }
        }

        private void ReturnBook()
        {
            Console.Write("Enter ticket number: ");
            string ticketNumber = Console.ReadLine();

            Console.Write("Enter book title: ");
            string bookTitle = Console.ReadLine();

            if (operations.ReturnBook(ticketNumber, bookTitle))
            {
                Console.WriteLine("Book returned successfully!");
            }
            else
            {
                Console.WriteLine("Error: Could not return the book.");
            }
        }
    }
}
