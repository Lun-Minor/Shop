using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Helpers
{
    /// <summary>
    /// Один размер в выпадающем списке с галочкой (работает так же, как SupplierFilter)
    /// </summary>
    public class SizeOption
    {
        public int Id { get; set; }
        public double Value { get; set; }
        public bool IsSelected { get; set; }

        public string Text { get { return SizeHelper.Format(Value); } }

        
        public override string ToString()
        {
            return Text;
        }
    }

   
    public class StockRow
    {
        public int SizeId { get; set; }
        public double SizeValue { get; set; }

      
        public string Qty { get; set; }

        public string SizeText { get { return "Размер " + SizeHelper.Format(SizeValue); } }
    }
}
