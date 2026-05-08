using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneBook
{
    public class Abonent
    {
        public string PhoneNumber { get; set; }
        public string Name { get; set; }
        public Abonent(string Name, string PhoneNumber)
        {
            this.Name = Name;
            this.PhoneNumber = PhoneNumber;
        }

    }
}
