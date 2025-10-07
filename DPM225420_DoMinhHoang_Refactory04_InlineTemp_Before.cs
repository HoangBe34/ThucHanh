using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThucHanhh
{
    class DPM225472_NguyenMinhTan_Refactory04_InlineTemp_Before
    {
        bool HasDiscount(Order order)
        {
            double basePrice = order.BasePrice();
            return basePrice > 1000;
        }
    }
}
