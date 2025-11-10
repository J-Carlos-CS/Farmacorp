using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaCorp.Domain.Entities
{
    public class BusinessStrategy
    {
        public int IdStrategy { get; set; }
        public string Name { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool Active { get; set; }
        public decimal MarginPercent { get; set; }
        public decimal SaleDiscountPercent { get; set; }
        public int? MinStockAfterSale { get; set; }
    }
}
