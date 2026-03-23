using System;
using System.Collections.Generic;
using System.Text;

namespace Library_Management_System
{
    public enum TransactionType
    {
        Borrow,
        Return
    }
    public class Transaction
    {
        public int Id;
        public string BookTitle;
        public string MemberName;
        public DateTime Date;
        public TransactionType Type;
    

    public Transaction(int id, string bookTitle, string memberName, TransactionType type)
        {
            Id = id;
            BookTitle = bookTitle;
            MemberName = memberName;
            Date = DateTime.Now;
            Type = type;
        }

        public void Display()
        {
            Console.WriteLine($"{Id} | {BookTitle} | {MemberName} | {Type} | {Date}");
        }
    }
}
