using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Novin.Tourino.Core.Entities.Base.BaseCommon
{
    public interface IRateble
    {
        
        public double AverageRate { get; set; }
        
        
        public int TotalRates { get; set; }


    }
}
