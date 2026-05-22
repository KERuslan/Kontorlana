using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlRab2
{
    internal class ActiveFilter : IFilter<Quest>
    {
        public bool Matches(Quest quest)
        { return quest.Status == "Active"; }
    }
}
