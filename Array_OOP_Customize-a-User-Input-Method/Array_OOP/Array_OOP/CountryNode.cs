using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// ============================================================================
// LINKED LIST NODE CLASS: CountryNode
// ============================================================================
namespace Array_OOP
{
    class CountryNode
    {
        public Size Data { get; set; }
        public CountryNode Next { get; set; }

        public CountryNode(Size data)
        {
            Data = data;
            Next = null;
        }
    }
}