using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThucHanhh
{
    class DPM225472_NguyenMinhTan_Refactory07_Remove_Assignments_to_Parameters_After
    {
        int Discount(int inputVal, int quantity)
        {
            int result = inputVal;

            if (quantity > 50)
            {
                result -= 2;
            }
            // ...
        }
    }
}
