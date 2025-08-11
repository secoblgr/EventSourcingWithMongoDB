using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Events
{
    public class PriceDecreamentEvent
    {
        public string ProductId { get; set; }
        public decimal DecreamnetAmount { get; set; }
    }
}
