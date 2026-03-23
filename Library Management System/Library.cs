using System;
using System.Collections.Generic;
using System.Text;
using static Library_Management_System.IFineCalculator;
namespace Library_Management_System
{
    public class Library
    {
        private Book[] books;
        private Member[] members;
        private Transaction[] transactions;

        private int bookIndex = 0;
        private int memberIndex = 0;
        private int transactionIndex = 0;

        public static int TotalBorrowedBooks { get; private set; }

        private IFineCalculator fineCalculator;

        public Library(int maxBooks, int maxMembers, int maxTransactions)
        {
            if (maxBooks <= 0 || maxMembers <= 0 || maxTransactions <= 0)
                throw new ArgumentException("Invalid sizes");

            books = new Book[maxBooks];
            members = new Member[maxMembers];
            transactions = new Transaction[maxTransactions];

            fineCalculator = new FineCalculator();
        }
       
        public bool AddBook(Book b)
        {
            if (b == null)
                return false;// invalid book

            if (bookIndex >= books.Length)
            {
                Console.WriteLine("Library book storage is full!");
                return false;
            }

            books[bookIndex++] = b;
            return true;
        }     
        private Book FindBook(int id)
        {

            foreach (var b in books)
            {
                if (b != null && b.Id == id)
                    return b;
            }
            return null; // Not found

        }

        public bool AddMember(Member? m)
        {
            if (m == null)
                return false; // invalid member

            if (memberIndex >= members.Length)
            {
                Console.WriteLine("Library member storage is full!");
                return false;
            }

            members[memberIndex++] = m;
            return true;
        }

        private Member FindMember(int id)
        {
            foreach (var m in members)
            {
                if (m != null && m.Id == id)
                    return m;
            }
            return null; // Not found
        }
        public bool BorrowBook(int memberId, int bookId)
        {
            Member m = FindMember(memberId);
            Book b = FindBook(bookId);

            if (m == null)
            {
                Console.WriteLine("Member not found!");
                return false;
            }

            if (b == null)
            {
                Console.WriteLine("Book not found in library!");
                return false;
            }

            // Check specific conditions FIRST
            if (b.IsBorrowed)
            {
                Console.WriteLine("Book already borrowed!");
                return false;
            }

            if (m.BorrowedCount >= m.GetMaxBorrowLimit())
            {
                Console.WriteLine("Borrow limit reached!");
                return false;
            }

            // Now safe to borrow
            m.BorrowBook(b);

            if (transactionIndex >= transactions.Length)
            {
                Console.WriteLine("Transaction storage is full!");
                return false;
            }

            transactions[transactionIndex++] =
                new Transaction(transactionIndex, b.Title, m.Name, TransactionType.Borrow);

            TotalBorrowedBooks++;

            Console.WriteLine($"{m.Name} successfully borrowed {b.Title}");
            return true;
        }

        public bool ReturnBook(int memberId, int bookId, int daysLate)
        {
            if (daysLate < 0)
            {
                Console.WriteLine("Invalid number of days late!");
                return false;
            }

            Member? m = FindMember(memberId);
            Book? b = FindBook(bookId);

            if (m == null)
            {
                Console.WriteLine("Member not found!");
                return false;
            }

            if (b == null)
            {
                Console.WriteLine("Book not found in library!");
                return false;
            }

            // ✅ Check BEFORE calling Member method (optional but consistent)
            if (!b.IsBorrowed)
            {
                Console.WriteLine("This book is not currently borrowed!");
                return false;
            }

            if (!m.ReturnBook(b))
            {
                Console.WriteLine("Book not found with this member!");
                return false;
            }

            if (transactionIndex >= transactions.Length)
            {
                Console.WriteLine("Transaction storage is full!");
                return false;
            }

            double fine = fineCalculator.CalculateFine(daysLate);

            transactions[transactionIndex++] =
                new Transaction(transactionIndex, b.Title, m.Name, TransactionType.Return);

            TotalBorrowedBooks--;

            Console.WriteLine($"{m.Name} returned {b.Title} and Late Fine = {fine}");
            return true;
        }

        public void PrintTransactions()
        {
            foreach (var t in transactions)
            {
                if (t != null)
                    t.Display();
            }
        }
    }
}
