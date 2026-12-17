using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Helpers
{

    public static class SizeHelper
    {
       
        public static string Format(double size)
        {
            return size.ToString("0.#");
        }

        public static string Summary(IEnumerable<double> sizes)
        {
            var list = sizes.OrderBy(s => s).ToList();

            if (list.Count == 0) return "не выбрано";
            if (list.Count <= 3) return string.Join(", ", list.Select(Format));

            return "от " + Format(list.First()) + " до " + Format(list.Last()) + " (всего " + list.Count + ")";
        }
    }
}
