using System;
using System.Collections.Generic;
using System.Text;

namespace Library_Management_System
{
    public class StudentMember : Member
    {
        public StudentMember(int id, string name, string phone) : base(id, name, phone)  { }
        
        public override int GetMaxBorrowLimit()
        {
            return 3 ;
        }



    }
}
