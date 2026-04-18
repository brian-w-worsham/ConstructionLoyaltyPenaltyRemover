# Copilot Instructions

This project is a Bannerlord singleplayer Harmony mod targeting .NET Framework 4.7.2.

## Goals

- Remove only the construction-speed penalties caused by low settlement loyalty.
- Keep all other vanilla construction calculations unchanged.
- Maintain compatibility with campaign and sandbox gameplay.

## Project Conventions

- Keep source in `src/ConstructionLoyaltyPenaltyRemover/`.
- Keep tests in `tests/ConstructionLoyaltyPenaltyRemover.Tests/`.
- Use `internal` for test-targeted helpers and expose internals via `InternalsVisibleTo`.
- Favor small pure helper methods for logic that should be unit-tested.
- Keep patch classes in the `Patches` folder.

## Patch Safety Rules

- Patch only `DefaultBuildingConstructionModel` methods related to daily construction power.
- Do not modify unrelated loyalty systems (security, militia, tax, etc.).
- Preserve high-loyalty bonus behavior and cultural/perk/building bonuses.
- Do not add save-data format changes.

## Build and Test

- Build: `dotnet build src/ConstructionLoyaltyPenaltyRemover/ConstructionLoyaltyPenaltyRemover.csproj -c Release`
- Test: `dotnet test tests/ConstructionLoyaltyPenaltyRemover.Tests/ConstructionLoyaltyPenaltyRemover.Tests.csproj`
- Deploy: `./deploy.ps1`

## Deploy Expectations

- Deployment target: `<Bannerlord>/Modules/ConstructionLoyaltyPenaltyRemover/`
- Required outputs:
  - `Module/SubModule.xml`
  - `bin/Win64_Shipping_Client/ConstructionLoyaltyPenaltyRemover.dll`
  - `bin/Win64_Shipping_Client/0Harmony.dll`
