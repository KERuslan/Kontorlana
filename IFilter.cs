using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlRab2
{
    interface IFilter<T>
    {
        bool Matches(T item);
    }
}
