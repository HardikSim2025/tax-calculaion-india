# Research: India Tax Calculator Desktop App

## Decision: .NET + SQL Server

- Chosen stack: .NET 8 with SQL Server Express / LocalDB.
- Rationale: .NET is the requested platform, and SQL Server Express/LocalDB is the most natural local persistence option for a Windows desktop application built with .NET.
- Alternatives considered: SQLite for simpler local storage; rejected because the user explicitly requested SQL Server.

## UI Framework

- Chosen: Windows-only desktop UI using WPF or WinUI.
- Rationale: the app is explicitly targeted at Windows users only, and WPF/WinUI provides the most natural native Windows desktop experience.
- Cross-platform MAUI is not needed for this feature.

## Tax Calculation Approach

- Implement a rule-based calculation engine for Indian income tax.
- Support both the old regime and the new regime using separate calculation paths with a shared taxable income model.
- Compare values by computing tax payable under each regime and recommending the lower-tax option.

## Database Model Approach

- Use SQL Server Express / LocalDB for local session persistence and optional historical scenario storage.
- EF Core will manage migrations and schema updates.
- Store user input scenarios, deduction records, and computed comparison results.

## Rationale Summary

- Maintaining compliance and accuracy is the top priority, so separating tax logic into a core domain project is important.
- Using SQL Server Express keeps the local data store aligned with the user's requested database technology.
- Friendly field guidance is best implemented with a desktop UI framework that supports rich form controls and tooltips.
