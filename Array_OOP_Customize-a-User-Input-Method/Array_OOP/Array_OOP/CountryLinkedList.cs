using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ============================================================================
// LINKED LIST CLASS: CountryLinkedList (handles Insert, Remove, Display)
// ============================================================================
namespace Array_OOP
{
    class CountryLinkedList
    {
        private CountryNode head;
        private int count;

        public int Count
        {
            get { return count; }
        }

        // ================================================
        // METHOD: Insert - Adds a country to linked list
        // ================================================
        public void Insert(Size country)
        {
            CountryNode newNode = new CountryNode(country);

            if (head == null)
            {
                head = newNode;
            }
            else
            {
                CountryNode current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            count++;
        }

        // ================================================
        // METHOD: Remove - Removes a country by name
        // ================================================
        public bool Remove(string countryName)
        {
            if (head == null)
                return false;

            // Check if head is the node to remove
            if (head.Data.CountryName.Equals(countryName, StringComparison.OrdinalIgnoreCase))
            {
                head = head.Next;
                count--;
                return true;
            }

            CountryNode current = head;
            while (current.Next != null)
            {
                if (current.Next.Data.CountryName.Equals(countryName, StringComparison.OrdinalIgnoreCase))
                {
                    current.Next = current.Next.Next;
                    count--;
                    return true;
                }
                current = current.Next;
            }

            return false;
        }

        // ================================================
        // METHOD: Display - Shows all countries in list
        // ================================================
        public void Display()
        {
            if (head == null)
            {
                Console.WriteLine("Linked List is empty!");
                return;
            }

            CountryNode current = head;
            int index = 1;

            while (current != null)
            {
                Console.Write($"[{index}] ");
                current.Data.DisplayCountries();
                current = current.Next;
                index++;
            }
        }
    }
}