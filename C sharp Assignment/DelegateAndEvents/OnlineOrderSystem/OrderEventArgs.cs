using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineOrderSystem
{
    public class OrderEventArgs:EventArgs
    {
        public Order Order { get; set; }

        public OrderEventArgs(Order order)
        {
           Order = order;
        }
    }
}
