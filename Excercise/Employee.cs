using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Excercise
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string JobTitle { get; set; }
        public int StartOfWorkingYear { get; set; }
        public List<string> Languages { get; set; }
        public string StreetAddress { get; set; }
        public string CityAddress { get; set; }
        public string GmailAddress { get; set; }
        public string PhoneNumber { get; set; }
    }
}
