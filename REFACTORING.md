# Refactoring Notes

## Step 1 — Extract data store interfaces and inject via constructor

### What was changed

- Created `IRebateDataStore` with `GetRebate` and `StoreCalculationResult`
- Created `IProductDataStore` with `GetProduct`
- Made `RebateDataStore` and `ProductDataStore` implement their respective interfaces
- Changed `RebateService` to receive `IRebateDataStore` and `IProductDataStore` via constructor (primary constructor syntax), removing all `new` instantiations from inside the class

### Why

**Dependency Inversion Principle (DIP)** — the original `RebateService` was directly instantiating `RebateDataStore` and `ProductDataStore` inside the `Calculate` method. This means the high-level service was tightly coupled to low-level infrastructure details. By introducing interfaces and injecting them, `RebateService` now depends on abstractions rather than concrete implementations.

**Testability** — with the dependencies hardcoded via `new`, it was impossible to control what `GetRebate` and `GetProduct` returned during unit tests. Injecting interfaces allows tests to pass mocks that return any desired state (null rebate, null product, specific amounts, etc.), making all logical branches reachable without a real database.

**Single Responsibility Principle (SRP)** — `RebateService` is now only responsible for the rebate calculation logic. The concern of *how* data is fetched or stored belongs entirely to the data store implementations, which are resolved outside the service (e.g. by a DI container or test setup).

Additionally, the second `new RebateDataStore()` that was instantiated inside the `if (result.Success)` block was also removed — the already-injected instance is reused instead.

---

## Step 2 — Write unit tests (xUnit + Moq)

### What was changed

- Added `Moq` NuGet package to `Smartwyre.DeveloperTest.Tests`
- Added a project reference from the test project to `Smartwyre.DeveloperTest`
- Created `RebateServiceTests.cs` with 18 tests covering all three incentive types
- Removed the placeholder `Test1` that threw `NotImplementedException`

### Test coverage

Each incentive type (`FixedCashAmount`, `FixedRateRebate`, `AmountPerUom`) is covered by:

| Scenario | Expected |
|---|---|
| Rebate not found (null) | `Success = false` |
| Product not found (null) | `Success = false` |
| Product does not support the incentive | `Success = false` |
| Key numeric values are zero | `Success = false` |
| All inputs valid | `Success = true` + correct amount stored |

`[Theory]` with `[InlineData]` is used for the zero-value cases (e.g. percentage/price/volume each being zero independently), keeping tests data-driven and avoiding duplication.

Each success test also verifies via `_rebateDataStore.Verify(...)` that `StoreCalculationResult` was called with the correct calculated amount.

### Bugs found and fixed by the tests

Writing the tests immediately revealed two real bugs in the original code:

**Bug 1 — Null check after dereference.** The `switch (rebate.Incentive)` on line 18 was evaluated before any null guard, causing a `NullReferenceException` whenever `GetRebate` returned `null`. The null checks inside the switch cases were therefore dead code for this scenario. Fixed by adding an early `return result` guard before the switch.

**Bug 2 — Missing null check for `product` in `FixedCashAmount`.** The other two cases had `if (product == null)` guards but `FixedCashAmount` did not, throwing a `NullReferenceException` when the product was not found. Fixed by the same unified upfront guard.

Both fixes also removed the now-redundant `if (rebate == null)` and `if (product == null)` branches that had been scattered inside the switch cases.

---

## Step 3 — Introduce the Strategy pattern for incentive calculators

### What was changed

- Created `IIncentiveCalculator` interface in `Smartwyre.DeveloperTest/Calculators/`
- Created three concrete implementations: `FixedCashAmountCalculator`, `FixedRateRebateCalculator`, `AmountPerUomCalculator`
- Refactored `RebateService` to receive `IEnumerable<IIncentiveCalculator>` via constructor and delegate all calculation logic to whichever calculator matches the rebate's incentive type
- Added a 19th test covering the case where no calculator is registered for the given incentive type

### New structure

```
Smartwyre.DeveloperTest/
  Calculators/
    IIncentiveCalculator.cs
    FixedCashAmountCalculator.cs
    FixedRateRebateCalculator.cs
    AmountPerUomCalculator.cs
  Services/
    RebateService.cs   ← now only orchestrates, holds no calculation logic
```

### Why

**Open/Closed Principle (OCP)** — the original `switch` statement forced any developer adding a new incentive type to open and modify `RebateService`. With this pattern, adding a new type means creating a new class that implements `IIncentiveCalculator` and registering it. `RebateService` never needs to change.

**Single Responsibility Principle (SRP)** — each calculator class has one job: validate and compute the rebate amount for its own incentive type. `RebateService` now has one job: fetch the data, find the right calculator, and persist the result if successful.

**Dependency Inversion Principle (DIP)** — `RebateService` depends on `IEnumerable<IIncentiveCalculator>` (abstraction). The concrete calculators are injected from outside, keeping the service unaware of which specific types exist.

**Liskov Substitution Principle (LSP)** — any `IIncentiveCalculator` implementation can be swapped in or out without affecting the service's behavior, as long as the contract is respected (`CanCalculate` correctly identifies responsibility, `Calculate` returns `0` on invalid inputs).

### How `RebateService` works now

```csharp
var calculator = calculators.FirstOrDefault(c => c.CanCalculate(rebate.Incentive));

if (calculator == null)
    return result; // no handler registered — fail gracefully

var rebateAmount = calculator.Calculate(rebate, product, request);

if (rebateAmount == 0)
    return result; // calculator signalled invalid inputs — fail

rebateDataStore.StoreCalculationResult(rebate, rebateAmount);
result.Success = true;
```

The convention that `Calculate` returns `0` to signal failure keeps the interface simple. A calculator never throws — it either returns a positive amount or zero.

---

## Step 4 — Implement the Runner

### What was changed

- Added a project reference from `Smartwyre.DeveloperTest.Runner` to `Smartwyre.DeveloperTest`
- Implemented `Program.cs` as a top-level statements console application that prompts the user for inputs and calls `RebateService`

### How it works

The Runner manually composes all dependencies (no DI container — unnecessary for a console entry point of this size) and runs the full calculation flow:

```
=== Rebate Calculator ===

Rebate Identifier: <input>
Product Identifier: <input>
Volume: <input>

Result: Success | Failed
```

The three calculators are wired up explicitly, mirroring exactly what a DI container registration would do:

```csharp
var service = new RebateService(
    new RebateDataStore(),
    new ProductDataStore(),
    [
        new FixedCashAmountCalculator(),
        new FixedRateRebateCalculator(),
        new AmountPerUomCalculator()
    ]);
```

### Note on the data stores

`RebateDataStore` and `ProductDataStore` are stubs — their `GetRebate` and `GetProduct` methods return empty objects (database access code was removed from the exercise). As a result, the Runner will always print `Result: Failed` in practice, because the returned rebate and product have no meaningful data. This is expected behaviour given the scope of the exercise.
