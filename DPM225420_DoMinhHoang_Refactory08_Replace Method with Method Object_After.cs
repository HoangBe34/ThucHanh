using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThucHanhh
{
    class DPM225472_NguyenMinhTan_Refactory08_Replace_Method_with_Method_Object_After
    {
        public class Order
        {
            // ...
            public double Price()
            {
                return new PriceCalculator(this).Compute();
            }
        }

        public class PriceCalculator
        {
            private double primaryBasePrice;
            private double secondaryBasePrice;
            private double tertiaryBasePrice;

            public PriceCalculator(Order order)
            {
                // Copy relevant information from the
                // order object.
            }

            public double Compute()
            {
                // Perform long computation.
            }
        }
    }
}
