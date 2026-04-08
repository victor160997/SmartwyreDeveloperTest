using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Calculators;

/// <summary>
/// Handles rebate calculations for the <see cref="IncentiveType.FixedCashAmount"/> incentive type.
/// In this model, the rebate is a flat cash value defined directly on the rebate record —
/// it does not vary with product price or purchase volume.
/// </summary>
public class FixedCashAmountCalculator : IIncentiveCalculator
{
    /// <summary>
    /// Returns <c>true</c> only when the incentive type is <see cref="IncentiveType.FixedCashAmount"/>,
    /// indicating that this calculator is responsible for handling the given rebate.
    /// </summary>
    public bool CanCalculate(IncentiveType incentiveType) =>
        incentiveType == IncentiveType.FixedCashAmount;

    /// <summary>
    /// Calculates the fixed cash rebate amount.
    /// <para>
    /// The rebate amount is taken directly from <see cref="Rebate.Amount"/> with no further
    /// multiplication — it is a flat cash incentive independent of price or volume.
    /// </para>
    /// <para>
    /// Returns <c>0</c> (signalling failure) if:
    /// <list type="bullet">
    ///   <item>The product does not support the <see cref="SupportedIncentiveType.FixedCashAmount"/> incentive.</item>
    ///   <item>The rebate amount is zero, meaning there is nothing to pay out.</item>
    /// </list>
    /// </para>
    /// </summary>
    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount))
            return 0;

        if (rebate.Amount == 0)
            return 0;

        return rebate.Amount;
    }
}
