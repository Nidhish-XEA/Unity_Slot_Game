# Lucky Reels Slot

Lucky Reels Slot is a small Unity slot machine game built for the Unity Developer Intern assignment. The player spends credits to spin three reels. A win is awarded when all stopped reels show the same symbol, with an optional Wild symbol feature that can double a compatible pair.

## Features

- Three-reel slot machine with a clear spin button and credit display.
- RNG-driven reel outcomes using one `System.Random` source per game session.
- Smooth reel spin animation with staggered stop timing and final settle bounce.
- Payout table for Cherry, Lemon, Bell, Diamond, Seven, and Wild symbols.
- Bonus Wild symbol: a Wild can complete a pair and doubles that matched payout.
- Runtime-created Unity UI, keeping the scene simple and the code easy to review.

## Project Structure

```text
Assets/
  Scripts/      Core game, reel, symbol, payout, and bootstrap code
  Editor/       WebGL build menu script
  Scenes/       Main scene
  Prefabs/      Reserved for prefab expansion
  Animations/   Reserved for animation clips
  UI/           Reserved for UI art/assets
  Sounds/       Reserved for future audio assets
Build/WebGL/    Browser-playable build folder
```

## How to Run in Unity

1. Open the `SlotMachineUnity` folder in Unity Hub.
2. Use Unity `2022.3 LTS` or a newer LTS version.
3. Open `Assets/Scenes/Main.unity`.
4. Press Play.

## How to Build WebGL

1. Install Unity WebGL Build Support from Unity Hub if it is not already installed.
2. Open the project.
3. Select `Build > Build WebGL`.
4. Unity will export the build to `Build/WebGL`.

## How to Run the Included WebGL Folder

The repository includes a lightweight browser-playable `Build/WebGL/index.html` version so reviewers can quickly try the game flow even before regenerating the Unity WebGL export.

From the project root:

```powershell
cd Build/WebGL
python -m http.server 8080
```

Then open `http://localhost:8080`.

## Thought Process

I kept the implementation intentionally small and reviewable. The slot machine has separated responsibilities: `SlotMachineController` manages game state and UI, `ReelController` owns reel animation, and `PayoutTable` evaluates outcomes. The scene is almost empty because `GameBootstrap` creates the game at runtime, which makes the project resilient if the scene is opened or rebuilt on another machine.

The core win rule follows the assignment: all reels matching gives a payout. I added a small classic-slot style bonus where Wild can complete a pair and double the payout, while triple Wild remains the highest jackpot.
