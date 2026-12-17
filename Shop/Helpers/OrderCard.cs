using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Shop.Helpers
{
    /// <summary>
    /// Карточка заказа для списка
    /// </summary>
    public class OrderCard
    {

        public OrderCard(Order o, IEnumerable<OrderProduct> lines)
        {
            Id = o.ID;
            Title = "Заказ № " + o.ID;
            Status = o.Status != null ? o.Status.Name.Trim() : "";
            Address = o.PVZ != null ? o.PVZ.Name.Trim() : "";
            Client = o.User != null ? CurrentUser.FullNameOf(o.User) : "";
            Code = o.Kod.HasValue ? o.Kod.Value.ToString() : "";
            DateOrder = o.DateOrder.ToString("dd.MM.yyyy");
            DateDelivery = o.DateDelivered.ToString("dd.MM.yyyy");
            Items = string.Join("\n", lines.OrderBy(t => t.IDTovar).Select(t =>
            {
                string name = t.Tovar != null ? t.Tovar.Articul + " — " + t.Tovar.Name : "товар " + t.IDTovar;
                return t.count.HasValue ? " " + name + " × " + t.count.Value : " " + name;
            }));
            Articul = string.Join(", ", lines.OrderBy(t => t.IDTovar).Select(t => (t.Tovar != null ? t.Tovar.Articul : "№ " + t.IDTovar)));

        }
        public string Articul { get; private set; }
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string Status { get; private set; }
        public string Address { get; private set; }
        public string Client { get; private set; }
        public string Code { get; private set; }
        public string DateOrder { get; private set; }
        public string DateDelivery { get; private set; }
        public string Items { get; private set; }

        public Visibility AdminVisibility { get { return CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed; } }
    }


    public class OrderLine
    {
        public string Articul { get; set; }
    }


   
}
