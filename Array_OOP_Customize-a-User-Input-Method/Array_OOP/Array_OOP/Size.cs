using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// ============================================================================
// DERIVED CLASS: Size (inherits from Countries)
// ============================================================================
namespace Array_OOP
{
    //Inherits Class Countries
    class Size : Countries
    {
        public string Population { get; set; }

        public Size(string countryName, string city, string currency, string population)
            : base(countryName, city, currency)
        {
            Population = population;
        }

        // Method overriding
        public override void DisplayCountries()
        {
            Console.WriteLine($"\n===== Countries you inputed =====\nCountry: {CountryName}\nCity: {City}\nCurrency: {Currency}\nPopulation: {Population}");
        }
    }
}