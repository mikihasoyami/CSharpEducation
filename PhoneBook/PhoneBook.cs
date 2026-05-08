using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneBook
{
    class PhoneBook
    {
        private static PhoneBook Instance;

        private PhoneBook() { }

        public static PhoneBook getInstance()
        {
            if (Instance == null)
                Instance = new PhoneBook();
            return Instance;
        }
    }
}
