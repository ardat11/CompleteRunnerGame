# Complete Runner Game

[![Core tests](https://github.com/ardat11/CompleteRunnerGame/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ardat11/CompleteRunnerGame/actions/workflows/ci.yml) · Unity 2022.3.17f1 · C#

A lane-steering runner with automatic shooting. Dodge enemy fire, collect upgrades, and reach the finish line with the highest score you can manage.

## How to play

Click or tap to start the countdown. Drag with the mouse or a finger to steer. The player moves forward and fires automatically. You start with one health point, so a single enemy bullet can end the run.

| Encounter | Effect |
| --- | --- |
| Coin | Adds 1 point |
| HigherCoin | Doubles a positive score or halves a negative score, rounding toward zero |
| LowerCoin or enemy contact | Subtracts 10 points |
| HigherFR | Halves the time between shots down to a minimum of 0.05 seconds |
| Finish line | Ends the run in victory |

## Code structure

- [RunSession](Assets/Scripts/Core/RunSession.cs) tracks the countdown, active run, and final result. Once the run ends, later collisions cannot change the outcome.
- [RunnerRules](Assets/Scripts/Core/RunnerRules.cs) defines gameplay rules. [ShotClock](Assets/Scripts/Core/ShotClock.cs) handles firing intervals.
- [DynamicJoystick](Assets/Scripts/MovePlayer/DynamicJoystick.cs) handles steering input. [CollissionManager](Assets/Scripts/Managers/CollissionManager.cs) connects Unity collisions to the game rules.

## Run in Unity

1. Clone the project with `git clone https://github.com/ardat11/CompleteRunnerGame.git`.
2. Add the cloned folder in Unity Hub and open it with **2022.3.17f1**.
3. Wait for package import, open [Assets/Scenes/SampleScene.unity](Assets/Scenes/SampleScene.unity), and press **Play**.

## Tests

The [NUnit suite](Assets/Tests/RunSessionTests.cs) covers countdown transitions, collision tags, positive and negative scores, firing intervals, and events after victory or defeat.

With the .NET 8 SDK installed, run this command from the repository root.

```sh
dotnet test .github/ci/CoreTests.csproj -c Release -- RunConfiguration.TreatNoTestsAsError=true
```

In Unity, open **Window → General → Test Runner → EditMode** and run `Runner.Tests`.

[GitHub Actions](https://github.com/ardat11/CompleteRunnerGame/actions/workflows/ci.yml) runs the same C# tests on branch pushes, pull requests, and manual runs. The job fails if it discovers no tests. It runs without the Unity Editor, so scene wiring, input, and rendering still need a Play Mode check.
