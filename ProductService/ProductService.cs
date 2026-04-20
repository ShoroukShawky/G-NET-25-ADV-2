using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__ADV.ProductService
{
    public class ProductServices
    {
        public List<T> SearchProducts<T>(List<T> items , Func<T , bool> condition)
        {
            List<T> result = [];
            foreach(var item in items)
            {
                if (condition(item))
                    result.Add(item);
            }
            return result;
        }


        public void PrintReport<T>(List<T> items, Action<T> action)

        {
            foreach (var item in items)
            {
                action(item);
            }
        }

        public List<T2> TransformProducts<T1 , T2>(List<T1> items , Func<T1 ,T2> transform )
        {
            List<T2> result = new List<T2>();
            foreach(var item in items)
            {
                result.Add(transform(item));
            }
            return result;
        }

        public List<T> FilterProducts<T>(List<T> items , Predicate<T> match)
        {
            List<T> result = new List<T>();
            foreach(var item in items)
            {
                if (match(item))
                    result.Add(item);
            }
            return result;
        }
    }


}
