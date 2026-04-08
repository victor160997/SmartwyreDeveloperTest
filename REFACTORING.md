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
