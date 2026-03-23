using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Library_Management_System
{
    public class TeacherMember : Member
    {
        public TeacherMember(int id, string name, string phone) : base(id, name, phone)  { }
        
        public override int GetMaxBorrowLimit()
        {
            return 5 ;
        }
    }
}
