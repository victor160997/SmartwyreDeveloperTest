using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Calculators;

public class AmountPerUomCalculator : IIncentiveCalculator
{
    public bool CanCalculate(IncentiveType incentiveType) =>
        incentiveType == IncentiveType.AmountPerUom;

    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom))
            return 0;

        if (rebate.Amount == 0 || request.Volume == 0)
            return 0;

        return rebate.Amount * request.Volume;
    }
}
