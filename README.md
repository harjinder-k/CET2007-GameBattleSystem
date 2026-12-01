# Game Character & Battle System (CET2007, Scenario 1)

A C# console application for turn-based battles. The player manages a collection of characters (Knight, Archer, Mage), can search and sort them, view their information, and fight one-on-one battles against a computer-controlled enemy. Characters and battle results are saved as JSON, and every battle action is written to a TXT log.

## Purpose

This project is the CET2007 *Functional Application Design and Development* assessment, Scenario 1. It demonstrates object-oriented design (classes, inheritance, interfaces, polymorphism, encapsulation), collections and generics, file handling (JSON and TXT), search and sort algorithms, exception handling, three design patterns and unit testing with MSTest.

## How to run (Visual Studio 2026)

1. Install **Visual Studio 2026** with the *.NET desktop development* workload (.NET 10 SDK).
2. Clone the repository (or unzip the source) and double-click **`GameBattleSystem.slnx`**.
3. In *Solution Explorer*, right-click the **GameBattleSystem** project and choose *Set as Startup Project*.
4. Press **Ctrl+F5** (run without debugging) or **F5** (run with debugging). The console window opens with the main menu.
5. To run the unit tests, open **Test > Test Explorer** and press **Run All Tests** (or **Ctrl+R, A**).

The data files (`characters.json`, `battles.json`, `battle_log.txt`) are copied to `bin\Debug\net10.0\Data\` on every build, and the program reads and writes them there.

## What the program does

Main menu:

| Option | Description |
|---|---|
| 1. Start Battle | Choose one of your characters by ID. A random different character becomes the enemy. |
| 2. Search Characters | Search by ID (binary search) or by name (linear search, partial and case-insensitive). |
| 3. Sort Characters | Sort by ID, name, type, health, attack or defence, ascending or descending (manual insertion sort). |
| 4. View Character Information | Shows the character table and the history of earlier battles. |
| 5. Exit | Saves characters and battle history to JSON and quits. |

Battle menu (repeated until someone reaches 0 health or the player quits):

| Action | Effect |
|---|---|
| 1. Attack | Normal attack. |
| 2. Defend | The enemy's next attack does half damage (minimum 1). |
| 3. Special ability | Knight: **Shield Bash** (extra damage). Archer: **Power Shot** (increased damage). Mage: **Heal** (restores health). |
| 4. View character information | Shows both fighters. Does not use a turn. |
| 5. Quit battle | Ends the battle immediately. |

After every player action (attack, defend or special ability) the enemy makes a normal attack.

### Rules

* Normal damage = attacker's attack − defender's defence (minimum 1).
* Shield Bash = normal damage + 8.
* Power Shot = 2 × attack − defence (minimum 1).
* Heal restores 25 health (never above the maximum).
* Battles use fresh full-health copies, so the saved characters are never damaged.

## Design choices

* **Encapsulation:** every `Character` field is private and exposed through read-only properties. Health can only change through `TakeDamage` and `Heal`.
* **Inheritance and polymorphism:** `Character` is abstract. `Knight`, `Archer` and `Mage` override `UseSpecialAbility`, so `Battle` can call it without knowing the type.
* **Interfaces:** `IBattleObserver` (observers), `IRepository<T>` (data access) and `IComparable<Character>` (natural ordering).
* **Generics and collections:** `List<Character>` in `CharacterManager`, a generic `JsonRepository<T>` used for both `CharacterData` and `BattleRecord`.
* **Design patterns**
  * *Singleton* – `Logger` (one shared log writer).
  * *Factory* – `CharacterFactory` creates the right subclass from a type name.
  * *Observer* – `Battle` notifies `ConsoleBattleObserver` (prints) and `LogBattleObserver` (writes to the log).
* **Algorithms (written by hand, no `List.Sort`/`Find`):** insertion sort (`CharacterSorter`), binary search by ID and linear search by name (`CharacterSearcher`).
* **File I/O:** `System.Text.Json` for JSON and `File.AppendAllText` for the TXT log.
* **Error handling:** custom exceptions `InvalidCharacterException` and `DataFileException`. A missing or corrupt `characters.json` never crashes the game; the default characters are loaded instead. All console input is validated with loops.
* **Minimal `Program.cs`:** it only creates `GameApp` and calls `Run()`.

## Project structure

```
GameBattleSystem.slnx
GameBattleSystem/              console application
  Program.cs
  Models/        Character, Knight, Archer, Mage, CharacterData, BattleRecord, SortCriteria
  Interfaces/    IBattleObserver, IRepository<T>
  Exceptions/    InvalidCharacterException, DataFileException
  Patterns/      Logger (Singleton), CharacterFactory (Factory), ConsoleBattleObserver, LogBattleObserver
  Services/      CharacterManager, Battle, JsonRepository<T>, DataPaths
  Algorithms/    CharacterSorter, CharacterSearcher
  UI/            GameApp, BattleRunner, InputHelper, ConsoleDisplay
  Data/          characters.json, battles.json, battle_log.txt
GameBattleSystem.Tests/        MSTest unit and integration tests (48 tests)
docs/diagrams/                 editable draw.io diagrams and PNG exports
```

## Tests

48 MSTest tests in seven fixtures, named `TestFixture_ClassNameTests` with methods named `Method_Scenario_Expected` (Arrange-Act-Assert):

| Fixture | Tests |
|---|---|
| `TestFixture_CharacterTests` | 11 |
| `TestFixture_CharacterFactoryTests` | 4 |
| `TestFixture_AlgorithmTests` | 8 |
| `TestFixture_JsonRepositoryTests` | 5 |
| `TestFixture_CharacterManagerTests` | 7 |
| `TestFixture_BattleTests` (includes a fake observer and integration tests) | 10 |
| `TestFixture_LoggerTests` | 3 |

## Diagrams

Editable draw.io files are in [`docs/diagrams`](docs/diagrams):

* [`class-diagram.drawio`](docs/diagrams/class-diagram.drawio) ([PNG](docs/diagrams/class-diagram.png)) – UML class diagram.
* [`sequence-diagrams.drawio`](docs/diagrams/sequence-diagrams.drawio) – four sequence diagrams (start battle, battle round, load characters, save battle).

![UML class diagram](docs/diagrams/class-diagram.png)
