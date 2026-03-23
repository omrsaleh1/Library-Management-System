using System;
using System.Collections.Generic;
using System.Text;

namespace Library_Management_System
{

    public abstract class Member
    {
        public int Id { get; }
        public string Name { get; }
        public string Phone { get; }

        protected Book[] borrowedBooks;
        protected int BorrowIndex;

        public int BorrowedCount => BorrowIndex;

        public Member(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;

            borrowedBooks = new Book[10];
            BorrowIndex = 0;
        }

        private int MaxAllowed => Math.Min(GetMaxBorrowLimit(), borrowedBooks.Length);

        public bool BorrowBook(Book book)
        {
            if (book == null)
            {
              //  Console.WriteLine("Invalid book!");
                return false;
            }

            if (BorrowIndex >= MaxAllowed)
            {
               // Console.WriteLine("Sorry, borrow limit reached!");
                return false;
            }

            if (book.IsBorrowed)
            {
               // Console.WriteLine("Book already borrowed!");
                return false;
            }

            borrowedBooks[BorrowIndex++] = book;
            book.IsBorrowed = true;
            return true;
        }
        public bool ReturnBook(Book? book)
        {
            if (book == null)
            {
                Console.WriteLine("Invalid book!");
                return false;
            }

            for (int i = 0; i < BorrowIndex; i++)
            {
                var borrowed = borrowedBooks[i];
                if (borrowed != null && borrowed.Id == book.Id)
                {
                    // Mark book as not borrowed
                    borrowed.IsBorrowed = false;

                    // Replace current slot with last borrowed book to keep array compact
                    borrowedBooks[i] = borrowedBooks[BorrowIndex - 1];
                    borrowedBooks[BorrowIndex - 1] = null;

                    BorrowIndex--;
                    return true;
                }
            }

            //Console.WriteLine("Book not found with this member!");
            return false;
        }

        public abstract int GetMaxBorrowLimit();

        // Operator Overloading
        public static bool operator >(Member m1, Member m2)
        {
            return m1.BorrowedCount > m2.BorrowedCount;
        }

        public static bool operator <(Member m1, Member m2)
        {
            return m1.BorrowedCount < m2.BorrowedCount;
        }

        public static int operator +(Member m1, Member m2)
        {
            return m1.BorrowedCount + m2.BorrowedCount;
        }
    }
}
