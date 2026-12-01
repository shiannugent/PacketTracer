namespace ParcelTrack.Services
{
    public class DeliveryFeeCalculator : IDeliveryFeeCalculator
    {
        public decimal CalculateFee(double weightKg, string parish)
        {
            decimal baseFee = 500m;

            // Round the weight UP to the next whole kg
            decimal roundedWeight = (decimal)Math.Ceiling(weightKg);

            decimal weightFee = roundedWeight * 150m;

            // Kingston and St Andrew have no additional charge
            decimal parishFee = 0m;

            if (!parish.Equals("Kingston",
                StringComparison.OrdinalIgnoreCase) &&
                !parish.Equals("St Andrew",
                StringComparison.OrdinalIgnoreCase))
            {
                parishFee = 300m;
            }

            return baseFee + weightFee + parishFee;
        }
    }
}