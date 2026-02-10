using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ============================================================================
// BASE CLASS: Countries
// ============================================================================
namespace Array_OOP
{
    class Countries// Base class
    {
        public string CountryName { get; set; }
        public string City { get; set; }
        public string Currency { get; set; }

        //Parametereized constructor
        public Countries(string countryName, string city, string currency)
        {
            CountryName = countryName;
            City = city;
            Currency = currency;
        }
        public virtual void DisplayCountries()
        {
            Console.WriteLine($"\n===== Countries you inputed =====\nCountry: {CountryName}\nCity: {City}\nCurrency: {Currency}");
        }
    }
}