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
