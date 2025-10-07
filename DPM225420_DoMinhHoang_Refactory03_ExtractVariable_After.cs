using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThucHanhh
{
    class DPM225472_NguyenMinhTan_Refactory03_ExtractVariable_After
    {
        void RenderBanner()
        {
            readonly bool isMacOs = platform.ToUpper().IndexOf("MAC") > -1;
            readonly bool isIE = browser.ToUpper().IndexOf("IE") > -1;
            readonly bool wasResized = resize > 0;

            if (isMacOs && isIE && wasInitialized() && wasResized)
            {
                // do something
            }
        }
    }
}
