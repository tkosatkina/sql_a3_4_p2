using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tkosatkina_assignment3_4_part2
{
    internal class Transaction
    {
        public int TransactionId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Region { get; set; }
        public string Category { get; set; }
        public string Product {  get; set; }
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
    }
}
