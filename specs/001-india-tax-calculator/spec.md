# Feature Specification: India Tax Calculator Desktop App

**Feature Branch**: `unassigned`
**Created**: 2026-05-01
**Status**: Draft
**Input**: User description: "create a desktop app for indian tax calulation app where it ask for all requiered field with friendly help and do calculation using new and old tax regime"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Calculate tax using new and old regimes (Priority: P1)

An individual wants to enter their income, deductions, and filing choices once and see both the old regime and new regime tax calculations side-by-side.

**Why this priority**: This is the core value of the app: accurate Indian tax calculation and direct comparison between regimes.

**Independent Test**: Enter a complete set of income values, select the regime comparison option, and verify that the application shows both old and new regime tax results.

**Acceptance Scenarios**:

1. **Given** a user has entered taxable salary, other income, and deductions, **when** they request a calculation, **then** the app displays both old regime and new regime tax payable with a clear summary.
2. **Given** a user selects the old regime or new regime option, **when** they view the results, **then** the app shows the corresponding tax computation and the difference between regimes.

---

### User Story 2 - Friendly input guidance for required fields (Priority: P2)

A user needs help understanding which fields are required and what values they should enter for Indian tax calculations.

**Why this priority**: Accurate input is essential to produce correct tax results, and friendly help reduces mistakes.

**Independent Test**: Open the input form and verify that each required field includes a short help description and that invalid or missing values produce clear guidance.

**Acceptance Scenarios**:

1. **Given** the user is on the input screen, **when** they focus or hover on a required field, **then** they see concise guidance explaining the field in Indian tax terms.
2. **Given** the user submits incomplete or invalid data, **when** they attempt to calculate tax, **then** the app highlights the problem fields and shows user-friendly correction advice.

---

### User Story 3 - Regime recommendation and comparison summary (Priority: P3)

A user wants to understand which tax regime results in lower tax for their financial profile and why.

**Why this priority**: Helping the user choose between regimes increases the app's practical usefulness.

**Independent Test**: Provide a tax scenario, calculate results, and verify that the app recommends the lower-tax regime with a short explanation.

**Acceptance Scenarios**:

1. **Given** tax results are calculated for both regimes, **when** the app presents the summary, **then** it indicates the cheaper regime and shows the difference in tax payable.
2. **Given** the user changes income or deduction values, **when** the app recalculates, **then** the recommended regime updates accordingly.

---

## Edge Cases

- What happens when required numeric fields are left blank or contain non-numeric characters?
- How does the app handle a deduction amount that exceeds reported income?
- How are zero income cases displayed in the comparison summary?
- What happens if the user switches the selected country or filing year after entering values? (If out of scope, the app should prompt the user to restart or clear the form.)

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST collect all required Indian tax input fields, including gross salary, other income, professional tax, investment deductions, HRA, and regime selection.
- **FR-002**: System MUST provide friendly, contextual help for each required field describing why the information is needed and how it affects tax.
- **FR-003**: System MUST calculate tax using both the old tax regime and the new tax regime for the entered inputs.
- **FR-004**: System MUST display a clear summary showing total taxable income, total deductions, tax payable under each regime, and the difference between regimes.
- **FR-005**: System MUST highlight the recommended regime based on the lower tax payable for the entered data.
- **FR-006**: System MUST validate required fields and display user-friendly error messages when input is missing, invalid, or inconsistent.
- **FR-007**: System MUST preserve entered data locally for the current session so the user can revise values and recalculate without losing progress.
- **FR-008**: System MUST provide an informational disclaimer that results are estimates based on current Indian tax rules and should be verified before filing.

### Key Entities *(include if feature involves data)*

- **Tax Scenario**: Represents a user's submitted income and deduction values, selected filing regime options, and calculation results.
- **Regime Comparison**: Represents the old and new regime tax outcomes, the difference in payable tax, and the recommended regime.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Users can complete required input and view both old and new regime tax summaries within 5 minutes of starting the app.
- **SC-002**: At least 90% of required input fields include contextual help text that is visible when the user focuses or inspects the field.
- **SC-003**: The app clearly shows the recommended regime and tax difference in a single comparison view for every completed calculation.
- **SC-004**: The app prevents calculation with invalid required inputs and shows clear correction guidance for every invalid field.
- **SC-005**: Users can determine the lower-tax regime for their case in under 30 seconds after results are displayed.

## Assumptions

- The app targets individual taxpayers in India and uses Indian income tax slabs, deductions, and regime rules.
- The desktop app is expected to work offline and does not require live connectivity to government services.
- Full electronic filing, account management, or return submission is out of scope for this feature.
- Tax rules and deductions are updated through app releases rather than live rule downloads.
- Local session persistence is sufficient for this feature; long-term cloud backup is not required.
