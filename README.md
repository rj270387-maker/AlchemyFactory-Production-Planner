# Alchemy Factory — Production & Ratio Planner (Overlay & Calculator)

A lightweight, performance-friendly desktop calculator and in-game HUD overlay for **Alchemy Factory**, built with C# (.NET 8 / WPF) by **RJohnDev**.

Stop guessing Brewer-to-Crusher ratios or hunting down hidden conveyor bottlenecks. Select any potion or endgame elixir, set your desired output per minute, and get exact machine counts, raw resource totals, and belt/pipe throughput warnings.

---

## Features

### Free Edition (Public Release)
- **Recursive Ratio Tree:** Automatically calculates exact and rounded-up machine counts from endgame elixirs down to raw herbs, crystals, and spring water.
- **Belt & Pipe Bottleneck Monitor:** Flags lines exceeding T1/T2 conveyor or pipe capacity (<85% Green OK, 85–100% Yellow Near Cap, >100% Red Bottleneck alert).
- **Factory Summary & Mana Load:** Instant totals for every building type, raw input per minute, and Mana power consumption.
- **1-Click Build Checklist:** Copy a clean, formatted build plan straight to your clipboard.
- **Moddable 
recipes.json:** All recipes, craft times, machine outputs, and belt/pipe speeds live in an external 
recipes.json next to the .exe—easy to tweak or update right after game patches.

### Supporter Pro Edition (Early Access on Boosty)
- **In-Game Mini-Overlay (F8):** Collapses into a compact, semi-transparent Always-on-Top HUD over your game window while you build.
- **Trade Stall Economics:** Calculates gross gold revenue and net profit per minute factoring in your shop Reputation Bonus (%).
- **Factory Presets (Save / Load JSON):** Export and share full production line setups.

> Get the **Supporter Pro Edition** and early access to v1.0 features on Boosty: https://boosty.to/rjohn_dev

---

## Installation & Usage

1. Download **AlchemyFactoryPlanner_v0.1_FreeDemo_win64.zip** from the Releases tab (or Nexus Mods).
2. Extract both AlchemyFactoryPlanner.exe and 
recipes.json into the same folder.
3. Run AlchemyFactoryPlanner.exe (standalone Windows x64 build—no separate .NET installation required).

### Customizing 
recipes.json
Open 
recipes.json in any text editor to adjust craft times (craftTimeSec), batch outputs (outputCount), or belt/pipe capacities (capacityPerMin) whenever a new game update drops.

---

## Roadmap (v1.0)
- [ ] Multi-output factory mode (calculate a full shop floor producing 3+ potions simultaneously)
- [ ] Overclock / machine upgrade tier modifiers
- [ ] Overlay opacity slider & custom hotkey binding
