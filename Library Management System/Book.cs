using System;
using System.Collections.Generic;
using System.Text;

namespace Library_Management_System
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Author { get; set; }
        public double Price { get; }
        public bool IsBorrowed { get; set; }
        public Book(int id, string title, string author, double price)
        {
            Id = id;
            Title = title;
            Author = author;
            Price = price;
            IsBorrowed = false;
        }

        
        public void Display() {
            Console.WriteLine($"Id: {Id}, Title: {Title}, Author: {Author}, Price: {Price}, Borrowed: {IsBorrowed}");
        }

    }
}
