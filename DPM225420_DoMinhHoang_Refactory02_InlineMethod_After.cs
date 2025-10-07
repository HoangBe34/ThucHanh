using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThucHanhh
{
    class DPM225472_NguyenMinhTan_Refactory02_InlineMethod_After
    {
        class PizzaDelivery
        {
            // ...
            int GetRating()
            {
                return numberOfLateDeliveries > 5 ? 2 : 1;
            }
        }
    }
}
