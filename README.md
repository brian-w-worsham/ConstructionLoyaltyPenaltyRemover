# Construction Loyalty Penalty Remover — Bannerlord Mod

Removes the **low-loyalty construction penalties** that normally slow or halt settlement project progress.

## What This Mod Changes

Bannerlord applies two construction penalties tied to settlement loyalty in the default building construction model:

- A scaling **negative factor** when loyalty is between `25` and `50`
- A hard **construction cap at 0** when loyalty is `25` or lower

This mod removes both penalties.

## What This Mod Does Not Change

The mod preserves all other vanilla construction inputs, including:

- Prosperity contribution
- Reserve boost spending
- Governor perk bonuses
- Building effects
- Market production contribution
- High-loyalty bonus
- Battanian cultural construction feat

## Features

- Zero configuration: enable and play
- Works in campaign and sandbox
- Uses Harmony patching with a narrowly scoped target
- Includes unit tests for core logic and patch behavior

## Prerequisites

- Mount & Blade II: Bannerlord
- .NET Framework 4.7.2 targeting pack
- Visual Studio 2022 or .NET SDK

## Project Structure

```text
ConstructionLoyaltyPenaltyRemover/
├── ConstructionLoyaltyPenaltyRemover.sln
├── deploy.ps1
├── README.md
├── copilot-instructions.md
├── Module/
│   └── SubModule.xml
├── src/
│   └── ConstructionLoyaltyPenaltyRemover/
│       ├── ConstructionLoyaltyPenaltyRemover.csproj
│       ├── ConstructionPowerRuntime.cs
│       ├── SubModule.cs
│       └── Patches/
│           └── ConstructionLoyaltyPenaltyPatch.cs
└── tests/
    └── ConstructionLoyaltyPenaltyRemover.Tests/
        ├── ConstructionLoyaltyPenaltyRemover.Tests.csproj
        ├── ConstructionLoyaltyPenaltyPatchTests.cs
        └── ConstructionPowerRuntimeTests.cs
```

## Build

```powershell
dotnet build src\ConstructionLoyaltyPenaltyRemover\ConstructionLoyaltyPenaltyRemover.csproj -c Release
```

## Run Tests

```powershell
dotnet test tests\ConstructionLoyaltyPenaltyRemover.Tests\ConstructionLoyaltyPenaltyRemover.Tests.csproj
```

## Deploy

```powershell
.\deploy.ps1
```

Or with a custom game path:

```powershell
.\deploy.ps1 -GameFolder "D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord"
```

## Player Installation

1. Copy this module into `<Bannerlord>\Modules\ConstructionLoyaltyPenaltyRemover\`.
2. Make sure the folder contains:
   - `Module\SubModule.xml`
   - `bin\Win64_Shipping_Client\ConstructionLoyaltyPenaltyRemover.dll`
   - `bin\Win64_Shipping_Client\0Harmony.dll`
3. Open the Bannerlord launcher.
4. Enable **Construction Loyalty Penalty Remover**.
5. Start or load a campaign save.

## Settings

This mod has **no settings file** and no in-game configuration. Once enabled, it is always active.

## How To Confirm It Works In Game

1. Capture or use a town/castle with low loyalty (below `50`, especially below `25`).
2. Queue a construction project in the settlement.
3. Observe daily construction progress over multiple days.
4. Compare behavior to vanilla expectations:
   - In vanilla, loyalty `<= 25` can push project construction to `0`.
   - With this mod enabled, construction should continue from other positive inputs instead of being zeroed by loyalty.
5. Optional A/B check:
   - Save, disable the mod, reload, and observe reduced/stalled construction.
   - Re-enable the mod and confirm construction resumes at a higher daily value.

## Compatibility

- Targets the default Bannerlord construction model method.
- Intended to be compatible with most mods that do not replace the same method.
- If another mod also overrides `DefaultBuildingConstructionModel` construction power methods, load order/patch precedence may affect results.
