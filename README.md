# Game Character and Battle System

This is my CET2007 project (Scenario 1). It is a console game written in C# where you pick a character and fight a turn-based battle against a computer enemy. 

## What it does

There are three types of character:

- Knight, special ability is Shield Bash (extra damage)
- Archer, special ability is Power Shot (strong shot)
- Mage, special ability is Heal (gets some health back)

Every character has an ID, name, type, health, attack and defence.

Main menu:

1. Start battle
2. Search characters (by ID or by name)
3. Sort characters (by ID, name, type, health, attack or defence)
4. View character information (also shows the old battles)
5. Exit (saves everything)

In a battle you can attack, defend, use your special ability, view information or quit. After each of your actions the enemy attacks you. If you defend, the next enemy attack does half damage. The battle ends when someone reaches 0 health.

## How to run

1. Open Visual Studio 2026 (with the .NET desktop development workload).
2. Open the file `GameBattleSystem.slnx`.
3. Make sure `GameBattleSystem` is the startup project.
4. Press Ctrl+F5 to run it. The menu shows in the console.
5. To run the tests go to Test > Test Explorer and click Run All Tests.

The data files are in the `Data` folder. They get copied next to the program when you build it.

## Design choices

- `Character` is an abstract class. `Knight`, `Archer` and `Mage` inherit from it and each one overrides `UseSpecialAbility`, so the battle code does not need to know which type it has.
- The fields in `Character` are private and I used properties to read them. Health only changes through `TakeDamage` and `Heal`.
- I used interfaces for the observers (`IBattleObserver`) and for saving data (`IRepository<T>`).
- Characters are kept in a `List<Character>`. `JsonRepository<T>` is a generic class that saves and loads a list of any type to JSON. I use it for the characters and for the battle history.
- Every battle action is written to `battle_log.txt`.
- Search and sort are written by hand: insertion sort, binary search by ID and linear search by name.
- If a file is missing or broken the program shows a message and loads the default characters instead of crashing. I made two custom exceptions for this (`DataFileException` and `InvalidCharacterException`). Input from the keyboard is checked in a loop until it is valid.
- `Program.cs` is very small. It only creates `GameApp` and calls `Run()`.

Design patterns I used:

- Singleton: `Logger`, so there is only one log writer.
- Factory: `CharacterFactory`, which creates the right type of character.
- Observer: `Battle` tells `ConsoleBattleObserver` (prints to the screen) and `LogBattleObserver` (writes to the log file) when something happens.

## Tests

There are 48 unit tests in the `GameBattleSystem.Tests` project (MSTest). They cover the characters, the factory, sorting and searching, the JSON saving and loading, the character manager, the battle and the logger.
