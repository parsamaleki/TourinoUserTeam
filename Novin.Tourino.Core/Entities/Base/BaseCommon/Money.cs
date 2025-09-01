using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Novin.Tourino.Core.Entities.Base.BaseCommon
{
    public class Money
    {
        public float Amount { get; set; }
        public string Currency { get; set; } = "IRR";
    }
}
