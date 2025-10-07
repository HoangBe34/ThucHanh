using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThucHanhh
{
    class DPM225472_NguyenMinhTan_Refactory03_ExtractVariable_Before
    {
        void RenderBanner()
        {
            if ((platform.ToUpper().IndexOf("MAC") > -1) &&
                 (browser.ToUpper().IndexOf("IE") > -1) &&
                  wasInitialized() && resize > 0)
            {
                // do something
            }
        }
    }
}
