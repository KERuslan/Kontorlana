using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlRab2
{
    internal class ExpensiveFilter : IFilter<Quest>
    {
        public bool Matches(Quest quest)
        { return quest.Reward >= 200; }
    }
}
