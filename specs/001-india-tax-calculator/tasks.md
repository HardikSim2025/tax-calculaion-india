# Tasks: India Tax Calculator Desktop App

**Input**: Design documents from `specs/001-india-tax-calculator/`
**Prerequisites**: `plan.md`, `spec.md`, `data-model.md`

## Phase 1: Setup (Shared Infrastructure)

- [x] T001 Create a new .NET 8 solution for the Indian tax calculator app in `src/TaxCalculator.sln`
- [x] T002 Create the Windows desktop UI project `src/TaxCalculator.App/TaxCalculator.App.csproj` using WPF or WinUI
- [x] T003 Create the core domain project `src/TaxCalculator.Core/TaxCalculator.Core.csproj`
- [x] T004 Create the data access project `src/TaxCalculator.Data/TaxCalculator.Data.csproj` and install Entity Framework Core packages
- [x] T005 Create the test project `src/TaxCalculator.Tests/TaxCalculator.Tests.csproj` and install `xUnit` and test runner packages
- [x] T006 Add `Microsoft.Data.SqlClient` and SQL Server Express / LocalDB connection support to `src/TaxCalculator.Data/`
- [x] T007 Add `FluentValidation` to `src/TaxCalculator.Core/` for validating tax input models
- [x] T008 Add initial `appsettings.Development.json` and `appsettings.json` to `src/TaxCalculator.App/` with a SQL Server `DefaultConnection`

---

## Phase 2: Foundational (Blocking Prerequisites)

- [x] T009 Define the `TaxScenario`, `TaxRegimeCalculation`, and `RegimeComparison` entities in `src/TaxCalculator.Core/Models/`
- [x] T010 Implement EF Core `DbContext` and entity configurations in `src/TaxCalculator.Data/TaxCalculatorDbContext.cs`
- [ ] T011 Create EF Core migrations for SQL Server schema in `resources/migrations/`
- [x] T012 Implement repository abstractions for saving and loading tax scenarios in `src/TaxCalculator.Data/Repositories/`
- [x] T013 Implement value object and validation rules for numeric tax inputs in `src/TaxCalculator.Core/Validation/`
- [x] T014 Implement the old regime tax calculation engine in `src/TaxCalculator.Core/Services/OldRegimeTaxCalculator.cs`
- [x] T015 Implement the new regime tax calculation engine in `src/TaxCalculator.Core/Services/NewRegimeTaxCalculator.cs`
- [x] T016 Implement shared tax summary computation and regime comparison logic in `src/TaxCalculator.Core/Services/TaxComparisonService.cs`
- [x] T017 Add unit tests for core tax calculations and validation rules in `src/TaxCalculator.Tests/Core/`

---

## Phase 3: User Story 1 - Calculate tax using new and old regimes (Priority: P1)

**Goal**: Provide both old and new regime tax calculations and display a side-by-side summary.

**Independent Test**: Enter valid income and deduction values, calculate, and verify both regime results appear correctly.

### Implementation

- [ ] T018 [US1] Create the main input view in `src/TaxCalculator.App/Views/MainWindow.xaml` with fields for salary, other income, deductions, and regime selection
- [ ] T019 [US1] Implement the main view model in `src/TaxCalculator.App/ViewModels/MainViewModel.cs` to bind inputs and calculation commands
- [ ] T020 [US1] Add a calculation command in `src/TaxCalculator.App/ViewModels/MainViewModel.cs` that invokes `TaxComparisonService`
- [ ] T021 [US1] Implement result models and binding support for old and new regime outputs in `src/TaxCalculator.App/Models/TaxResultViewModel.cs`
- [ ] T022 [US1] Add UI result panels in `src/TaxCalculator.App/Views/MainWindow.xaml` showing old regime tax, new regime tax, and total differences
- [ ] T023 [US1] Add local session persistence of the last entered scenario in `src/TaxCalculator.App/Services/SessionPersistenceService.cs`
- [ ] T024 [US1] Write integration-style tests for the calculation flow in `src/TaxCalculator.Tests/App/MainViewModelTests.cs`

---

## Phase 4: User Story 2 - Friendly input guidance for required fields (Priority: P2)

**Goal**: Guide users through required fields with inline help and validation feedback.

**Independent Test**: Verify every required field shows guidance and invalid input produces clear messages.

### Implementation

- [ ] T025 [US2] Add help text and tooltips for each required input field in `src/TaxCalculator.App/Views/MainWindow.xaml`
- [ ] T026 [US2] Implement field-level validation messages in `src/TaxCalculator.App/ViewModels/MainViewModel.cs`
- [ ] T027 [US2] Add required field indicators and clear user guidance text in `src/TaxCalculator.App/Views/MainWindow.xaml`
- [ ] T028 [US2] Handle missing or non-numeric input gracefully in `src/TaxCalculator.Core/Validation/TaxScenarioValidator.cs`
- [ ] T029 [US2] Add tests for validation messages and invalid input handling in `src/TaxCalculator.Tests/Core/ValidationTests.cs`
- [ ] T030 [US2] Ensure the app does not run calculation when required fields are invalid in `src/TaxCalculator.App/ViewModels/MainViewModel.cs`

---

## Phase 5: User Story 3 - Regime recommendation and comparison summary (Priority: P3)

**Goal**: Recommend the lower-tax regime and explain the result clearly.

**Independent Test**: Calculate a scenario and verify the app highlights the cheaper regime and shows the tax difference.

### Implementation

- [ ] T031 [US3] Add recommendation logic to `src/TaxCalculator.Core/Services/TaxComparisonService.cs`
- [ ] T032 [US3] Add the recommended regime and tax-difference summary to `src/TaxCalculator.App/Models/TaxResultViewModel.cs`
- [ ] T033 [US3] Display the recommended regime and comparison summary in `src/TaxCalculator.App/Views/MainWindow.xaml`
- [ ] T034 [US3] Add a short explanation line in the UI describing why the recommended regime is better
- [ ] T035 [US3] Add tests for recommendation selection and summary output in `src/TaxCalculator.Tests/Core/TaxComparisonTests.cs`

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Complete final refinements and ensure stability across stories.

- [ ] T036 Add an informational disclaimer in `src/TaxCalculator.App/Views/MainWindow.xaml` that results are estimates based on current Indian tax rules
- [ ] T037 Add error logging and exception handling to `src/TaxCalculator.App/App.xaml.cs` and service startup
- [ ] T038 Add application-level UI styling and accessible form layout in `src/TaxCalculator.App/Styles/`
- [ ] T039 Add documentation for setup and usage to `specs/001-india-tax-calculator/quickstart.md`
- [ ] T040 Add SQL Server migration execution instructions to `specs/001-india-tax-calculator/quickstart.md`
- [ ] T041 Review and update the data model in `src/TaxCalculator.Core/Models/` for any missing deduction fields or regime inputs
- [ ] T042 Run full unit and integration test suite in `src/TaxCalculator.Tests/` and fix any reported issues

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately.
- **Foundational (Phase 2)**: Depends on Setup completion.
- **User Stories (Phase 3+)**: Depend on Foundational completion.
- **Polish (Final Phase)**: Depends on all user stories being implemented.

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Foundational is complete.
- **User Story 2 (P2)**: Can start after Foundational is complete and should be independent of story implementation.
- **User Story 3 (P3)**: Can start after Foundational is complete and should be independent of story implementation.

### Within Each Story

- Core validation and data models before UI binding.
- Service and calculation logic before result display.
- UI rendering after domain and service logic are in place.

## Parallel Execution Opportunities

- **Setup**: `T002`, `T003`, `T004`, `T005`, `T006`, `T007`, `T008` can be worked in parallel by different team members.
- **Foundational**: `T009`–`T017` can be split across domain modeling, data access, and calculation service workstreams.
- **User Stories**: `US1`, `US2`, and `US3` tasks can proceed in parallel once foundational services are ready.
- **Polish**: UI styling, docs updates, and test run tasks can be parallelized.

## Implementation Strategy

### MVP First

1. Complete Phase 1: Setup.
2. Complete Phase 2: Foundational.
3. Complete Phase 3: User Story 1.
4. Validate calculation output independently.
5. Add friendly field guidance and validation.
6. Add regime recommendation summary.

### Incremental Delivery

1. Finish Setup and Foundational phases.
2. Deliver `US1` for core calculation value.
3. Add `US2` to improve input quality and user help.
4. Add `US3` to deliver regime recommendation.
5. Polish and document the complete Windows desktop experience.
