using System;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            double categoryCoefficient;
            if (categoryId == 1) categoryCoefficient = 2.3;
            else if (categoryId == 2) categoryCoefficient = 4.5;
            else return -1;

            double lossRate;
            if (supplierId == 1) lossRate = 0.001;
            else if (supplierId == 2) lossRate = 0.005;
            else return -1;

            if (count <= 0 || price <= 0)
                return -1;

            if (discount < 0 || discount > 1)
                return -1;

            double baseVolume = count * (price * (1.0 - discount)) * categoryCoefficient;
            double withReserve = baseVolume / (1.0 - lossRate);
            return (int)Math.Ceiling(withReserve);
        }
    }
}
