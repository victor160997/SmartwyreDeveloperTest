using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Calculators;

/// <summary>
/// Handles rebate calculations for the <see cref="IncentiveType.FixedRateRebate"/> incentive type.
/// In this model, the rebate is proportional to the total value of goods purchased:
/// a fixed percentage of the product price is applied across the entire volume sold.
/// </summary>
public class FixedRateRebateCalculator : IIncentiveCalculator
{
    /// <summary>
    /// Returns <c>true</c> only when the incentive type is <see cref="IncentiveType.FixedRateRebate"/>,
    /// indicating that this calculator is responsible for handling the given rebate.
    /// </summary>
    public bool CanCalculate(IncentiveType incentiveType) =>
        incentiveType == IncentiveType.FixedRateRebate;

    /// <summary>
    /// Calculates the fixed-rate rebate amount using the formula:
    /// <code>
    /// rebateAmount = Product.Price × Rebate.Percentage × Request.Volume
    /// </code>
    /// <para>
    /// All three factors must contribute to a meaningful result: the percentage defines the
    /// rate, the price defines the base value per unit, and the volume scales the total.
    /// </para>
    /// <para>
    /// Returns <c>0</c> (signalling failure) if:
    /// <list type="bullet">
    ///   <item>The product does not support the <see cref="SupportedIncentiveType.FixedRateRebate"/> incentive.</item>
    ///   <item>The rebate percentage is zero — no rate means no rebate.</item>
    ///   <item>The product price is zero — there is no base value to apply the rate against.</item>
    ///   <item>The request volume is zero — no units sold means no rebate to pay out.</item>
    /// </list>
    /// </para>
    /// </summary>
    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate))
            return 0;

        if (rebate.Percentage == 0 || product.Price == 0 || request.Volume == 0)
            return 0;

        return product.Price * rebate.Percentage * request.Volume;
    }
}
