<!--
Version change: template → 1.0.0
Modified principles: none (initial draft)
Added sections: Compliance & Quality Constraints; Development Workflow
Removed sections: none
Templates reviewed: .specify/templates/plan-template.md (✅ reviewed), .specify/templates/spec-template.md (✅ reviewed), .specify/templates/tasks-template.md (✅ reviewed)
Follow-up TODOs: none
-->

# Tax Calculator India Constitution

## Core Principles

### 1. Accurate Indian Tax Compliance
All calculations MUST align with Indian income tax law, current slabs, deductions, exemptions, and surcharge rules.
Rationale: The desktop app exists to provide reliable, jurisdictionally correct outcomes for Indian taxpayers.

### 2. Transparent Calculation Trust
The app MUST clearly show inputs, intermediate tax components, and assumptions for every result.
Rationale: Transparency builds user confidence and enables users to verify values against their own records.

### 3. Privacy-First Data Handling
User financial data MUST remain local by default, stored securely, and never shared without explicit consent.
Rationale: Financial privacy is essential for trust and compliance with expectations around personal tax information.

### 4. India-Centric Usability
The app MUST support Indian income categories, deduction sections, tax slabs, and common filing scenarios with simple, localized workflows.
Rationale: A desktop tax calculator for India must reflect native user expectations and reduce input friction for Indian filers.

### 5. Stable Desktop Delivery
The desktop app MUST be maintainable, testable, offline-capable, and update-ready while minimizing external dependencies.
Rationale: Users need a dependable tool for tax planning and calculation even when internet access is unavailable.

## Compliance & Quality Constraints

- The product MUST use an explicit, testable rule engine for Indian tax slab calculations and deduction logic.
- All tax rule updates MUST include a regression test covering the changed rule and an example case.
- The application MUST validate inputs and reject impossible values with clear, actionable messages.
- The desktop release MUST prioritize data integrity, accuracy, and consistent behavior across supported platforms.

## Development Workflow

- Feature work MUST begin with a spec describing the user scenario, taxable income types, and expected output.
- Every tax rule or UI flow change MUST be accompanied by unit tests and at least one example-based verification case.
- Changes to compliance logic MUST be code-reviewed by a second maintainer familiar with Indian tax norms.
- Major changes to deduction or slab handling MUST include a documented migration note and test coverage for prior behavior.

## Governance

- This constitution is the authoritative guide for project decisions and tradeoffs.
- Amendments MUST be proposed in a PR, clearly described, and approved by maintainers before release.
- Version updates MUST follow semantic versioning: initial release 1.0.0, with MAJOR bumps for breaking compliance or UI contract changes, MINOR for new capabilities, PATCH for clarifications and fixes.
- Compliance review MUST occur before any production desktop release; reviewers MUST verify accuracy against Indian tax examples.

**Version**: 1.0.0 | **Ratified**: 2026-05-01 | **Last Amended**: 2026-05-01
