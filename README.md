# Sliding Block Escape

[![CI](https://github.com/TomerBenSimhon/sliding-block-escape/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/TomerBenSimhon/sliding-block-escape/actions/workflows/ci.yml)

A sliding-block puzzle game for Android, built in Unity 6.

Blocks on a grid slide only along their own axis. Clear a path so the red target block can exit the board on the right.

![Gameplay: dragging blocks, solving a level and moving to the next one](docs/gameplay.gif)

> Status: in development. Playable from Level 01 to Level 10, with a live C# server that checks every solution it receives. See the [Roadmap](docs/ROADMAP.md).

## Features

- **Touch drag input:** blocks follow the finger, stop at walls and other blocks, and snap to the grid on release.
- **10 levels in a row:** a Next button on the win screen, hidden on the last level.
- **Saved progress:** the game continues on the level you were playing, even after the app is closed.
- **A C# server** that replays the moves of a win with the same rules code as the game ([details](#server)).
- **A BFS solver** that proves every level is solvable and finds its fewest-moves solution (par).
- **A custom level editor** inside Unity, with one-click validation by the solver.
- **250 automated tests:** 171 for the puzzle core (which runs without the engine), 64 for saving, networking and the editor tools, and 15 for the server.
- **CI on every pull request:** GitHub Actions runs the Core and server tests with .NET, the Unity tests and an Android build, and uploads the APK for download.

## Server

After a win, the game sends only the level id and the list of moves. The server replays them on **its own copy of the level**, with the **same C# rules** the game uses (the `Core` project), so the client can't send an easier board or moves that break the rules.

```mermaid
sequenceDiagram
    participant Game as Game (Unity)
    participant Server as Server (Cloud Run)
    Game->>Game: show the win screen, save progress
    Game->>Server: POST /v1/levels/level-03/solutions (the moves)
    Server->>Server: replay every move with Core
    alt the moves solve the level
        Server-->>Game: 200
    else an illegal move, or not solved
        Server-->>Game: 422 and the reason
    end
```

![Solving level 04 next to the Unity Console: after the win, the server check says Verified](docs/server-check.gif)

**Try it:** [level-03 on the live server](https://sliding-block-server-312413230778.me-west1.run.app/v1/levels/level-03). The first request can take a few seconds, because the server sleeps when nobody uses it.

- **The player never waits.** The request runs in the background after the win screen is shown. It has a 10-second timeout and up to 3 tries, and the game plays the same offline. For now the result is only logged: nothing depends on it until there is a leaderboard.
- **"Wrong" and "couldn't check" are different results.** A `422` means the moves don't solve the level. No internet or a server error means the solution couldn't be checked, and is never treated as a bad one.
- **Tested through real HTTP requests:** 15 integration tests start the whole app in memory with `WebApplicationFactory`.
- **Deployed on every merge to `main`:** after the Core and server tests pass, GitHub Actions builds a Docker image, pushes it and deploys it to Google Cloud Run. GitHub signs in with Workload Identity Federation, so no Google key is stored anywhere.

## Level editor

![Level editor: moving a block, then validating the level with the solver](docs/level-editor.gif)

A custom `EditorWindow` (**Sliding Block → Level Editor**) for building levels:

- Click to select a block, drag to move it, or edit position, length, axis and target in the panel.
- Add and delete blocks; create, duplicate and save level assets; step through levels with Previous / Next.
- Full Undo / Redo: every edit goes through `SerializedObject`.
- **Validate** runs the solver on the level and shows the result: unsolvable, or solvable in N moves with the states explored, the time, and the solution. The fewest-moves count is saved in the level as its par.

## Solver

`BoardSolver` is a breadth-first search over board states. BFS explores all positions 1 move away, then 2 moves away, and so on, so the first solved state it finds is always a shortest solution.

- **Compact states:** a block can only slide along its own axis, so a state is just one coordinate per block. `BoardStateCodec` packs those coordinates into a single `ulong` (3 bits per block on a 6×6 board), which makes states cheap to hash and compare.
- **One dictionary for two jobs:** it maps each state to the state and move it came from. That makes it the visited set and the breadcrumb trail for rebuilding the path.
- **Results for the current levels** (measured outside Unity, .NET 10):

| Level | Par | States explored | Time |
| --- | --- | --- | --- |
| 01 | 2 | 3 | < 0.1 ms |
| 03 | 3 | 12 | 0.1 ms |
| 05 | 5 | 72 | 0.8 ms |
| 06 | 6 | 4,306 | 61 ms |
| 08 | 8 | 2,432 | 31 ms |
| 10 | 10 | 3,473 | 49 ms |

## Tech stack

| Area | Choice |
| --- | --- |
| Engine | Unity 6 (6000.6), URP 2D renderer |
| Dependency injection | VContainer |
| Async | UniTask |
| Tweens | LitMotion |
| Save data | A JSON file (crash-safe writes) with the current level id and best moves per level |
| Testing | Unity Test Framework (Edit Mode), NUnit, `WebApplicationFactory` for the server |
| Input | Input System (touch drag) |
| CI/CD | GitHub Actions: `dotnet test` on Core and the server, GameCI Unity tests and Android build, server deploy |
| Backend | ASP.NET Core minimal API (.NET 10), reuses `Core` to verify solutions |
| Networking | `UnityWebRequest` with UniTask, behind an `IBackendClient` interface |
| Cloud | Docker on Google Cloud Run; Firestore for players and saves (planned) |
| Cloud save | Offline-first, with versions and a merge rule for conflicts (planned) |
| Leaderboard | Redis sorted sets (planned) |
| Remote config and A/B tests | Our own `/config` endpoint on the backend (planned) |
| Content loading | Levels as JSON from the backend (planned); Addressables (stretch) |

## Project layout

Each code folder under `Assets/_Project/` is its own assembly, so the puzzle core cannot depend on Unity. The projects under `dotnet/` compile the same `Core` files with plain .NET.

```
Assets/_Project/
  Core/        Pure C#: board, blocks, moves, rules, state codec, BFS solver (no UnityEngine)
  Data/        LevelData and LevelPack ScriptableObjects
  Editor/      Level editor window, validation, and the levels export
  Game/        MonoBehaviour views, input, presenters, the VContainer scope
  Levels/      Level assets and level packs
  Services/    The save file and the backend client (cloud save and remote config planned)
  UI/          (planned) Menu screens: views + presenters (MVP)
  *.Tests/     Edit Mode tests for Core, Services and Editor
content/
  levels.json  The levels, exported from the Unity assets. The server reads this file
dotnet/
  SlidingBlock.Core/          Core compiled with .NET, plus Core.Tests to run its tests without Unity
  SlidingBlock.Server/        The ASP.NET Core server and its Dockerfile
  SlidingBlock.Server.Tests/  Integration tests for the server
```

## Architecture

The game uses **MVP** (Model-View-Presenter) with **dependency injection** (VContainer). The model lives in `Core`, which is pure C# with no `UnityEngine` reference, so every puzzle rule can be unit tested without the engine. Views are passive MonoBehaviours, and presenters connect them to the model.

```mermaid
flowchart LR
    subgraph Game["Game (Unity)"]
        Input[BoardInput]
        BoardPresenter
        WinPresenter[WinScreenPresenter]
        BoardViews[BoardView / BlockView]
        WinView[WinScreenView]
        Layout[BoardLayout]
        CurrentLevel
    end

    subgraph Core["Core (pure C#)"]
        Board
    end

    subgraph Services["Services"]
        Progress[SavedProgress]
        Backend[IBackendClient]
    end

    Input --> BoardPresenter
    Input --> Board
    Input --> Layout
    BoardPresenter --> Board
    BoardPresenter --> Layout
    BoardPresenter --> BoardViews
    WinPresenter --> WinView
    WinPresenter --> BoardPresenter
    WinPresenter --> CurrentLevel
    WinPresenter --> Progress
    WinPresenter --> Backend
    BoardPresenter -. Solved .-> WinPresenter
    WinView -. RestartClicked / NextClicked .-> WinPresenter
```

Solid arrows are direct calls (the class holds a reference). Dotted arrows are C# events. Nothing in `Core` references `Game`.

`GameLifetimeScope` is the composition root. It loads the saved progress from a JSON file, falls back to the first level if the saved level is no longer in the `LevelPack`, builds the `Board` from that level, and injects everything through constructors.

**A move, step by step**

1. `BoardInput` reads the pointer each frame (`ITickable`). On press, it converts the screen point to a cell with `BoardLayout` and asks `Board` which block is there and how far it can slide.
2. While dragging, it clamps the offset and calls `BoardPresenter.PreviewDrag`, so the block follows the finger.
3. On release, it rounds to whole cells and calls `BoardPresenter.EndDrag`.
4. The presenter validates and applies the move on `Board` (`CanMove`, `ApplyMove`), then animates the `BlockView` with LitMotion. An invalid or zero-length move snaps back.
5. After the animation, if `Board.IsSolved`, the presenter raises `Solved`, and `WinScreenPresenter` shows the win screen, saves a new best result, and sends the moves to the server in the background. Next is shown unless this is the last level.
6. Next saves the next level id and reloads the scene. Restart reloads the scene on the same level.

**Testing:** 171 NUnit tests cover `Core`: positions, blocks, moves, board rules, state encoding, the BFS solver, replaying a solution and player progress. They run both in Unity and with plain .NET. 61 more cover `Services` (the save file and the backend client), and 3 check that `levels.json` matches the level assets.

## Roadmap

The plan grows the game into a small live game. Details, design decisions and status are in [docs/ROADMAP.md](docs/ROADMAP.md).

| Phase | What | Status |
| --- | --- | --- |
| 1 | CI/CD with GitHub Actions: tests on every pull request, Android APK artifact | Done |
| 2 | C# backend on Google Cloud: replaying the player's moves with the same `Core` rules (done), cloud save and a Redis leaderboard (planned) | In progress |
| 3 | Profiling on a real Android phone, with before/after numbers | Planned |
| 4 | LiveOps: remote config, an A/B test, analytics events, a daily level | Planned |
| 5 | Stretch: 2-player race over WebSockets with Protobuf, Addressables | Stretch |

## Getting started

1. Install Unity 6000.6.2f1 with Android Build Support.
2. Install [Git LFS](https://git-lfs.com).
3. Clone the repo and run `sh tools/git/setup.sh` from its root (Git Bash). This enables LFS and registers Unity Smart Merge for scenes and prefabs.
4. Open the folder in Unity Hub and open `Assets/_Project/Scenes/Game.unity`.
