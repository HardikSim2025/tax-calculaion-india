# Implementation Plan: India Tax Calculator Desktop App

**Branch**: `001-india-tax-calculator` | **Date**: 2026-05-01 | **Spec**: specs/001-india-tax-calculator/spec.md

## Summary

Build a desktop tax calculator for Indian taxpayers using .NET and SQL Server. The app will collect required fields with friendly field-level guidance, calculate tax under both the old and new regimes, and present a side-by-side comparison with a recommended regime.

## Technical Context

**Language/Version**: .NET 8 (C#)
**Primary Dependencies**: Windows desktop UI using WPF or WinUI, Entity Framework Core, Microsoft.Data.SqlClient, SQL Server Express / LocalDB, FluentValidation, xUnit
**Storage**: SQL Server Express / LocalDB for local desktop data persistence
**Testing**: xUnit for unit tests, EF Core in-memory tests, UI test strategy for Windows desktop flows
**Target Platform**: Windows desktop only (WPF/WinUI)
**Project Type**: desktop-app
**Performance Goals**: Instant calculation (<100ms) for local data, smooth UI interactions, lightweight DB footprint
**Constraints**: Offline-capable, local-only data storage by default, secure numeric validation, accurate Indian tax regime logic
**Scale/Scope**: Single-user desktop application for individual taxpayers

## Constitution Check

- The plan matches the constitution: accuracy-first, transparent results, local privacy, India-specific usability, stable desktop delivery.
- No constitutional gates are violated.

## Project Structure

src/
├── TaxCalculator.App/          # UI project and presentation layer
├── TaxCalculator.Core/         # Domain models, tax rules, calculation engine
├── TaxCalculator.Data/         # EF Core data access, migrations, repository abstractions
└── TaxCalculator.Tests/        # Unit tests and domain validation tests

resources/
├── migrations/                 # EF Core migrations (SQL Server schema)

tests/
├── unit/                       # Domain and calculation tests

**Structure Decision**: A single .NET solution with separate projects for UI, core logic, data access, and tests. This keeps tax rules isolated from the UI and supports clean architecture.

## Complexity Tracking

No constitution violations detected. The desktop UI framework is now confirmed as Windows-only using WPF or WinUI.
