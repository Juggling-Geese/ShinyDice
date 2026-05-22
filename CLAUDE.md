# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Build
dotnet build ShinyDice.sln

# Run all tests
dotnet test

# Run tests with a specific configuration
dotnet test --configuration UnitTesting

# Run a single test class
dotnet test --filter "ClassName=RolledDiceTests"

# Run a single test method
dotnet test --filter "FullyQualifiedName~RolledDiceTests.RolledDiceTest"

# Restore dependencies
dotnet restore ShinyDice.sln
```

## What this library is

ShinyDice is a .NET 8.0 game engine library implementing [Firefly: Shiny Dice](https://boardgamegeek.com/boardgame/163170/firefly-shiny-dice), a 1–5 player press-your-luck dice game. The library is consumed by a separate UI repository. It is **not yet complete** — most game logic is stubbed out. See the implementation plan in memory (`project_implementation_plan.md`) for phase status.

### Game rules summary

- 15 dice total: 7 brown outlaw crew, 3 white passenger crew, 5 black foes
- 3 rounds; most Victory Points (VP) wins
- Each turn: roll all dice → use Wash/River reroll abilities → draw mission card → foes strike → combat → Keep Flyin' or Lay Low
- Foe effects: Niska KOs a crew die, Saffron moves crew to Cargo Hold, Badger steals a supply die
- Scoring: 1 VP per distinct foe *type* defeated; ½ VP per supply; end-game supplies worth 50 pts each
- Keep Flyin': re-roll and risk losing all current-turn VP; Lay Low: bank VP and end turn

## Architecture

Two projects: **Game/** (core library) and **GameTests/** (unit tests using MSTest + xUnit + FluentAssertions).

### Dice system

```
Die (abstract)
├── CrewDie (abstract)
│   ├── OutlawDie  (OutlawName: Mal, Zoey, Wash, Kaylee, Jayne, Supplies, Any)
│   └── PassengerDie  (PassengerName: Book, River, Simon, Inara, Supplies, Any)
└── FoeDie  (FoeName: None, Niska, Saffron, Badger)
```

`DiceExtensions` provides `Roll()` extension methods (using `Random`). Collection wrappers:
- **`CrewDice`** — lists of OutlawDie and PassengerDie; `Supplies` property filters to supply-face dice
- **`FoeDice`** — list of FoeDie; exposes `Niska`/`Saffron`/`Badger` as counts
- **`RolledDice`** — combines FoeDice + CrewDice for a single turn (default: 5 foes, 3 passengers, 7 outlaws)

### Board state (GameMat)

**`Mat`** is the game board, holding all zone containers:
- **`Serenity`** — active crew available for combat
- **`KO`** — crew KO'd by Niska; holds both CrewDice and FoeDice
- **`CargoHold`** — crew locked by Saffron
- **`Supplies`** — supply-face dice only; filters on add
- **`Foes`** — wraps FoeDice; exposes per-type counts
- **`MissionCardDeck`** / **`DiscardPile`** — card draw and discard

`GameMatContainer` (abstract) → `GameMatCrewContainer` (abstract) → `Serenity`, `CargoHold`, `Supplies`.
`Mat` has `KOCrew(CrewDie)` and `KOFoe(FoeDie)` but is **missing** `SendToCargoHold(CrewDie)` (needed for Saffron).

### Turn logic (PhaseOne.cs)

Four step classes — only StepOne is meaningfully implemented:

- **`StepOne`**: Rolls all 15 dice; `CanReRollCrew()` (Wash present), `CanReRollFoes()` (River present), `CanApplyBonus()` (4+ distinct outlaws), `ShouldEndTurn()` (any foe count >4); produces a `Mat` via `CreateNewGameMat()`
- **`StepTwo`**: Empty stub — should draw a mission card
- **`StepThree`**: Partial — `IsMissionShiny()` works; foe strike phase and combat are stubs
- **`StepFour`**: Empty stub — should implement Keep Flyin' / Lay Low

### Mission cards

`MissionCardDeck` loads `MissionCards/cards.csv` (38 cards, copied to output on build) via CsvHelper. CSV columns: Title, Type, Description, Reward, Requirements (pipe-separated die names). `MissionType` enum: `Default`, `Escape`, `Bushwacked`, `Gorram`, `Sabotage`, `Shiny`.

### Testing

Tests mix xUnit `[Fact]` and MSTest `[TestMethod]` attributes. Use FluentAssertions (`.Should().Be(...)`) for all assertions in new tests.

## Known bugs (fix before adding new features)

| Location | Bug |
|---|---|
| `MissionCard.cs:60` | `MeetsRequirements` returns `false` when a die *matches* — condition is inverted |
| `MissionCardDeck.cs:103` | `ShuffleDeck` calls `Deck.ToArray()` then shuffles the copy; `Deck` list is never reordered |
| `GameMatCrewContainer.cs:8` | `_crew` is `private`; subclasses (`Serenity`, `CargoHold`) cannot expose their dice collections to callers |
| `Supplies.cs:11` | Declares its own `_crew` field, shadowing the inherited base field; two separate stores exist simultaneously |

## Architectural gaps (not yet built)

- No `Game` class — nothing tracks players, current round (1–3), or turn order
- `Player.VictoryPoints` is a single int — needs `BankedVP` + `CurrentTurnVP` split for the "lose all on failure" mechanic
- `Reward` is description-only — needs a numeric VP value for the scoring engine
- `StepOne` always constructs fresh dice — Keep Flyin' re-rolls need to accept surviving crew from the prior turn
- Character special abilities for Mal, Zoe, Jayne, Kaylee, Simon, Inara, Book are not yet defined (physical rulebook is the authoritative source; not fully documented online)
