using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Module_13_1
{
    internal class Journal
    {
        public string Name { get; set; }
        public string Firma { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public int PagesCount { get; set; }

        public Journal() { }
    }
}
