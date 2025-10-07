using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThucHanhh
{
    class DPM225472_NguyenMinhTan_Refactory02_InlineMethod_Before
    {
        class PizzaDelivery
        {
            // ...
            int GetRating()
            {
                return MoreThanFiveLateDeliveries() ? 2 : 1;
            }
            bool MoreThanFiveLateDeliveries()
            {
                return numberOfLateDeliveries > 5;
            }
        }
    }
}
