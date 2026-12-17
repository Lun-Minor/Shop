using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop
{
    public static class Core
    {

        public static ShopShoesEntities NewContext()
        {
            return new ShopShoesEntities();
        }







        public static int NextTovarId(ShopShoesEntities db)
        {
            return (db.Tovar.Max(t => (int?)t.ID) ?? 0) + 1;
        }

      
        public static int NextStockId(ShopShoesEntities db)
        {
            return (db.ProductStock.Max(s => (int?)s.ID) ?? 0) + 1;
        }

     
        public static int NextOrderId(ShopShoesEntities db)
        {
            return (db.Order.Max(o => (int?)o.ID) ?? 0) + 1;
        }

      
  
    }
}
