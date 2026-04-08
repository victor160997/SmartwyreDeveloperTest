using System.Collections.Generic;
using System.Linq;
using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService(
    IRebateDataStore rebateDataStore,
    IProductDataStore productDataStore,
    IEnumerable<IIncentiveCalculator> calculators) : IRebateService
{
    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        var rebate = rebateDataStore.GetRebate(request.RebateIdentifier);
        var product = productDataStore.GetProduct(request.ProductIdentifier);
        var result = new CalculateRebateResult();

        if (rebate == null || product == null)
            return result;

        var calculator = calculators.FirstOrDefault(c => c.CanCalculate(rebate.Incentive));

        if (calculator == null)
            return result;

        var rebateAmount = calculator.Calculate(rebate, product, request);

        if (rebateAmount == 0)
            return result;

        rebateDataStore.StoreCalculationResult(rebate, rebateAmount);
        result.Success = true;

        return result;
    }
}
