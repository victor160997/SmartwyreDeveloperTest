using System;
using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;

var service = new RebateService(
    new RebateDataStore(),
    new ProductDataStore(),
    [
        new FixedCashAmountCalculator(),
        new FixedRateRebateCalculator(),
        new AmountPerUomCalculator()
    ]);

Console.WriteLine("=== Rebate Calculator ===");
Console.WriteLine();

Console.Write("Rebate Identifier: ");
var rebateIdentifier = Console.ReadLine();

Console.Write("Product Identifier: ");
var productIdentifier = Console.ReadLine();

Console.Write("Volume: ");
var volumeInput = Console.ReadLine();

if (!decimal.TryParse(volumeInput, out var volume))
{
    Console.WriteLine("Invalid volume. Please enter a numeric value.");
    return;
}

var request = new CalculateRebateRequest
{
    RebateIdentifier = rebateIdentifier,
    ProductIdentifier = productIdentifier,
    Volume = volume
};

var result = service.Calculate(request);

Console.WriteLine();
Console.WriteLine($"Result: {(result.Success ? "Success" : "Failed")}");
