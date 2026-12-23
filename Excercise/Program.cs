using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Excercise
{
    class Program
    {
        static List<Employee> listOfEmployees = new List<Employee>()
                {
                    new Employee() {Id = 208378456, FirstName = "Avrahaam", LastName = "Menachem", Age = 34, StartOfWorkingYear = 2012, CityAddress = "Haifa", StreetAddress = "Herztel", JobTitle = "Developer", PhoneNumber = "0587658763", GmailAddress = "Avrahaam3@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 209879653, FirstName = "Tzvi", LastName = "Vais", Age = 57, StartOfWorkingYear = 1996, CityAddress = "Haifa", StreetAddress = "Barzily", JobTitle = "Electronics Engineer", PhoneNumber = "0545673689", GmailAddress = "054567@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 204678265, FirstName = "Shimon", LastName = "Cohen", Age = 45, StartOfWorkingYear = 2005, CityAddress = "Q.Moztkin", StreetAddress = "Bar Elan", JobTitle = "QA Tester", PhoneNumber = "0538769456", GmailAddress = "Shim05@gmail.com", Languages = new List<string>(){"Hebrew", "English", "French" } },
                    new Employee() {Id = 206989067, FirstName = "Moshe", LastName = "Dobolsky", Age = 24, StartOfWorkingYear = 2016, CityAddress = "Nesher", StreetAddress = "Shita", JobTitle = "QA Tester", PhoneNumber = "0589087345", GmailAddress = "Mosh90@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 207876845, FirstName = "David", LastName = "Tal", Age = 30, StartOfWorkingYear = 2009, CityAddress = "Haifa", StreetAddress = "Prachim", JobTitle = "Electronics Engineer", PhoneNumber = "0578906745", GmailAddress = "05789@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 203879564, FirstName = "Haim", LastName = "Buzaglo", Age = 42, StartOfWorkingYear = 1980, CityAddress = "Haifa", StreetAddress = "Michael", JobTitle = "Manager", PhoneNumber = "0548976832", GmailAddress = "Haim100@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 204567898, FirstName = "Yaakov", LastName = "Genut", Age = 35, StartOfWorkingYear = 2003, CityAddress = "Aco", StreetAddress = "Begin", JobTitle = "Developer", PhoneNumber = "0589098793", GmailAddress = "38456@gmail.com", Languages = new List<string>(){"Hebrew", "English" , "French"} },
                    new Employee() {Id = 204578982, FirstName = "Shalom", LastName = "Levinsky", Age = 28, StartOfWorkingYear = 2014, CityAddress = "Haifa", StreetAddress = "Hertzel", JobTitle = "Developer", PhoneNumber = "0527854966", GmailAddress = "Shalom@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 204567876, FirstName = "Meir", LastName = "Frid", Age = 37, StartOfWorkingYear = 2005, CityAddress = "Q.Motzkin", StreetAddress = "Bar eilan", JobTitle = "Secretary", PhoneNumber = "0548967835", GmailAddress = "054896@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                };

        //1
        public double avg1(List<Employee> listOfEmployees)
        {
            return listOfEmployees.Select(e => e.Age).Average();
        }

        //2
        public Employee big(List<Employee> listOfEmployees)
        {
            return listOfEmployees.OrderByDescending(y => y.Age).FirstOrDefault();
        }

        //3
        public List<Employee> memoyan(List<Employee> listOfEmployees)
        {
            return listOfEmployees.OrderBy(employee => employee.Age).ToList();  
        }

        //4
        public int get(int year)
        {
            return 2027 - year;
        }
        public int sumYear(List<Employee> listOfEmployees)
        {
            return listOfEmployees.Sum(e => get(e.StartOfWorkingYear));
        }

        //5
        public int sumEmployee(List<Employee> listOfEmployees)
        {
            return listOfEmployees.Count(a => a.StartOfWorkingYear < 2000);
        }

        //6
        public Employee manager(List<Employee> listOfEmployees)
        {
            return listOfEmployees.FirstOrDefault(m => m.JobTitle == "Manager");
        }

        //7
        public Employee tzarfatit(List<Employee> listOfEmployees)
        {
            return listOfEmployees.FirstOrDefault(t => t.Languages.Contains("French"));
        }

        //8
        public bool family(List<Employee> listOfEmployees)
        {
            return listOfEmployees.Any(o => o.LastName == "Cohen");
        }

        //9
        public bool langh(List<Employee> listOfEmployees, string lan)
        {
            return listOfEmployees.All(o => o.LastName.Contains(lan));
        }

            static void Main(string[] args)
        {
          
      
        }
    }
  
}
