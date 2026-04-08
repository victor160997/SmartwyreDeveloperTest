using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Calculators;

/// <summary>
/// Handles rebate calculations for the <see cref="IncentiveType.AmountPerUom"/> incentive type.
/// In this model, the rebate is a fixed cash value earned for each unit of measure (UoM) sold —
/// it does not depend on the product price, only on how many units were purchased.
/// </summary>
public class AmountPerUomCalculator : IIncentiveCalculator
{
    /// <summary>
    /// Returns <c>true</c> only when the incentive type is <see cref="IncentiveType.AmountPerUom"/>,
    /// indicating that this calculator is responsible for handling the given rebate.
    /// </summary>
    public bool CanCalculate(IncentiveType incentiveType) =>
        incentiveType == IncentiveType.AmountPerUom;

    /// <summary>
    /// Calculates the per-unit rebate amount using the formula:
    /// <code>
    /// rebateAmount = Rebate.Amount × Request.Volume
    /// </code>
    /// <para>
    /// The rebate amount represents the cash value earned per unit of measure sold.
    /// Multiplying it by the volume gives the total rebate for the transaction.
    /// Unlike <c>FixedRateRebate</c>, the product price plays no role in this calculation.
    /// </para>
    /// <para>
    /// Returns <c>0</c> (signalling failure) if:
    /// <list type="bullet">
    ///   <item>The product does not support the <see cref="SupportedIncentiveType.AmountPerUom"/> incentive.</item>
    ///   <item>The rebate amount is zero — there is no per-unit value to pay out.</item>
    ///   <item>The request volume is zero — no units sold means no rebate to pay out.</item>
    /// </list>
    /// </para>
    /// </summary>
    public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (!product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom))
            return 0;

        if (rebate.Amount == 0 || request.Volume == 0)
            return 0;

        return rebate.Amount * request.Volume;
    }
}
