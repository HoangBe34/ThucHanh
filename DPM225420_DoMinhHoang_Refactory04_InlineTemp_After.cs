using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThucHanhh
{
    class DPM225472_NguyenMinhTan_Refactory04_InlineTemp_After
    {
        bool HasDiscount(Order order)
        {
            return order.BasePrice() > 1000;
        }
    }
}
