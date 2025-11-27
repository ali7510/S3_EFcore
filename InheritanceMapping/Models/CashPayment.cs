using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceMapping.Models
{
    internal class CashPayment : Payment
    {
        public int Currency { get; set; }
    }
}
