# Alchemy Factory — Production & Ratio Planner (Overlay & Calculator)

A lightweight, performance-friendly desktop calculator and in-game HUD overlay for **Alchemy Factory**, built with C# (.NET 8 / WPF) by **RJohnDev**.

Stop guessing Brewer-to-Crusher ratios or hunting down hidden conveyor bottlenecks. Select any potion, planetary relic, or endgame elixir, set your desired output per minute and in-game research levels, and get exact machine counts, raw resource totals, and belt/pipe throughput warnings.

---

## Features

### Free Edition (Public Release — v1.0.0)
* **Full Game Database (v1.1.5024):** Includes all **144 items** and **25 machines** — from basic herbs and metals up to gems, jewelry, and all planetary relics (*Jupiter, Saturn, Mars, Venus, Mercury, Luna, Sol, Philosopher's Stone*).
* **Research Levels Integration:** Live calculation for **Logistics Efficiency** (+25%/lvl), **Throwing Efficiency** (+25%/lvl), **Factory Efficiency** (+25%/lvl), and **Alchemy Skill** (+6%/lvl extractor output).
* **Recursive Ratio Tree:** Automatically calculates exact and rounded-up machine counts down to raw herbs, crystals, and spring water.
* **Belt & Pipe Bottleneck Monitor:** Flags lines exceeding conveyor, catapult, cannon, or pipe capacity (`<85%` Green OK, `85-100%` Yellow Near Cap, `>100%` Red Bottleneck alert).
* **Factory Summary & Mana Load:** Instant totals for every building type, raw input per minute, and Mana power consumption.
* **1-Click Build Checklist:** Copy a clean, formatted build plan straight to your clipboard.
* **Moddable `recipes.json`:** All recipes, craft times, machine outputs, and belt/pipe speeds live in an external `recipes.json` next to the `.exe`—easy to tweak or update right after game patches.

### Supporter Pro Edition (Boosty)
* **In-Game Mini-Overlay (`F8`):** Collapses into a compact, semi-transparent Always-on-Top HUD over your game window while you build.
* **Trade Stall Economics:** Calculates gross gold revenue and net profit per minute factoring in your shop Reputation Bonus (%).
* **Factory Presets (Save / Load JSON):** Export and share full production line setups.

> Get the **Supporter Pro Edition** on Boosty: [https://boosty.to](https://boosty.to/rjohn_dev)

---

## Installation & Usage

1. Download **`AlchemyFactoryPlanner_v1.0.0_FreeDemo_win64.zip`** from the [Releases]([https://github.com](https://github.com/rj270387-maker?tab=repositories)) tab (or Nexus Mods).
2. Extract both `AlchemyFactoryPlanner.exe` and `recipes.json` into the same folder.
3. Run `AlchemyFactoryPlanner.exe` (standalone Windows x64 build—no separate .NET installation required).

### Customizing `recipes.json`
Open `recipes.json` in any text editor to adjust craft times (`craftTimeSec`), batch outputs (`outputCount`), or belt/pipe capacities (`capacityPerMin`) whenever a new game update drops.

---

## Roadmap
- [x] Full 144-item database (Game v1.1.5024) & Research / Upgrade level modifiers (`v1.0.0`)
- [ ] Multi-output factory mode (calculate a full shop floor producing 3+ potions simultaneously)
- [ ] Export / Import upgrade URL presets (`?setupgrades=...`)
- [ ] Overlay opacity slider & custom hotkey binding


