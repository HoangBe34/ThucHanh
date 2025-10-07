using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThucHanhh
{
    void PrintOwing()
    {
        this.PrintBanner();
        this.PrintDetails();
    }

    void PrintDetails()
    {
        Console.WriteLine("name: " + this.name);
        Console.WriteLine("amount: " + this.GetOutstanding());
    }
}
