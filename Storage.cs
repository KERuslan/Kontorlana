using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlRab2
{
    class Storage<T>
    {
        private List<T> items = new List<T>();
        public event GameEvent<T> OnLoaded;
        public event GameEvent<T> OnSelected;

        public void Add(T item)
        {
            items.Add(item);
            OnLoaded?.Invoke(item);
        }

        public List<T> GetAll()
        {
            return items;
        }
        public IEnumerable<T> LazyFilter(IFilter<T> filter)
        {
            foreach (var item in items)
            {
                if (filter.Matches(item))
                {
                    OnSelected?.Invoke(item);
                    yield return item;
                }
            }
        }
    }
}
