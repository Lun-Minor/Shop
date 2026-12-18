using WSUniversalLib;

var calculation = new Calculation();
Items = string.Join("\n", lines.OrderBy(t => t.IDTovar).Select(t =>
{
    string name = t.Tovar != null ? t.Tovar.Articul + " — " + t.Tovar.Name : "товар " + t.IDTovar;
    string line = t.count.HasValue ? " " + name + " , " + t.count.Value : " " + name;
    if (t.Tovar == null || !t.count.HasValue)
        return line + " — объем закупки не рассчитан";

    int units = calculation.GetQuantityForOrder(
        t.Tovar.IDCateogry,
        t.Tovar.IDSupplier,
        t.count.Value,
        (float)t.Tovar.Price,
        (float)(t.Tovar.Sale / 100m));

    return units < 0
        ? line + " — объем закупки не рассчитан"
        : line + " — закупка " + units;
}));
Purchase = Items;
