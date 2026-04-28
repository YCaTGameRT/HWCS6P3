using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS6P3 {
    interface IClientAntiCafe {
        double TotalCost();

        //static double payInHour;

        string FullName { set; get; }
        int Hours { set; get; }
    }
}
