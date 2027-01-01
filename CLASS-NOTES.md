# Class notes: ProjectMental2030

This is the running log of lessons. Read it at the start of every session, and add an entry after every lesson. It's the record of what has been learned and what needs revisiting.

**Current milestone:** First-person character controller (walk, sprint, attack placeholder, mouse look, collision).

## Open decisions

- [x] Input system: New Input System, decided by the owner in Lesson 3. Already set up in the project: `com.unity.inputsystem` 1.17.0 in `Packages/manifest.json`, and `activeInputHandler: 1` in `ProjectSettings/ProjectSettings.asset`.
- [x] Unity version: 6000.3.5f2 (from `ProjectSettings/ProjectVersion.txt`). Installed on ORONIUSLAPTOP.
- [ ] Unity's External Script Editor set to Visual Studio 2026? Owner to check in Edit > Preferences > External Tools.
- [ ] Uncommitted work in the repo (`Assets/Scripts/PlayerCam.cs`, `SampleScene.unity`, `.idea/`, `ProjectSettings/SceneTemplateSettings.json`). At session 1, `git status` was clean, and these files are already tracked and committed. Owner to check GitHub Desktop's Changes tab and update this item.

## How to approach writing code

The owner knows C# syntax from college. The gap is deciding what to write and in what order (raised in Lesson 4). Method for every script:

1. Write the steps in plain English as comments, one per line. No C# yet.
2. For each step, ask two things: what does the script need to remember (a variable), and which Unity call gives it to me?
3. Write one step, test it (`Debug.Log` or run the game), then move on.

## Revisit list

Concepts the owner should review again before moving on. Remove an item once the owner explains it back correctly.

- Merge conflicts vs automatic merges (Lesson 0). Owner needed a worked example. Explain back without a hint before removing.
- Default components by object type: Transform on every object, Sprite Renderer for 2D, Mesh Renderer and Box Collider for a 3D Cube (Lesson 1).
- Actions vs bindings: the script asks for an action such as "Attack," and the input asset holds the key or button (Lesson 3). Owner needed a hint.
- Button vs Value, and why Move is a Value with Vector2 (Lesson 4). Owner needed many hints. Explain back without hints once the Move action exists.
- Where lookups belong: `FindAction` in `Start` (once), the result stored in a variable, and read in `Update`. Owner reached this with hints (Lesson 4 coding). Explain it back without hints.
- Variables and syntax in code: declared above `Start` when they must survive between frames; declared inside `Update` when they're used in one frame. Angle brackets hold types, parentheses hold inputs. Owner needed many hints on syntax (Lesson 4 coding).
- Speed times `Time.deltaTime` as a per-frame step (Lesson 2). Owner needed several hints, so explain it back without hints once the movement script exists.

## Lesson log

Copy this template for each lesson:

```
### Lesson N: Title
**Date:**
**Computer:**
**Covered:** The concept(s) and why they matter for the controller.
**Built:** What the owner wrote, and where (file names).
**Explained back:** Yes / Partly / No, and what was missing.
**Still unclear:**
**Revisit:**
**Next step:**
```

---

### Lesson 0: Setup
**Date:** 2026-12-25
**Computer:** ORONIUSLAPTOP
**Status:** Complete. Setup confirmed, External Script Editor set, Git explained (merge conflicts moved to the revisit list).
**Covered:** Installed tools: Unity 6000.3.5f2 (via Unity Hub), Visual Studio Community 2026, GitHub Desktop, and Git. Git basics: commit saves a snapshot in the history on this computer. Push sends commits to GitHub. Pull brings in other computers' commits, so pull before starting work. Git merges automatically when two people change different parts of a file. A merge conflict happens when both change the same part, and a person must choose.
**Built:** Nothing in code. No game files changed.
**Explained back:** Partly. Commit, push, and pull were right after hints. Merge conflicts needed a worked example. The owner first answered "I don't know," then got both merge cases right.
**Still unclear:** Merge conflicts in a real file, not just the paragraph example.
**Revisit:** Merge conflicts vs automatic merges. The habit of pulling before you start work.
**Next step:** None. Lesson 0 is complete.

---

### Lesson 1: GameObjects and components
**Date:** 2026-12-25
**Computer:** ORONIUSLAPTOP
**Status:** Complete. The hands-on build was skipped at the owner's request.
**Covered:** Everything in a scene is a GameObject. Components add behavior to a GameObject: Transform (position, rotation, scale), Camera, CharacterController, and your own scripts. The Inspector shows a selected GameObject's components. A script is a component (a MonoBehaviour), and that is how `PlayerCam.cs` runs on its GameObject.
**Built:** Nothing. The owner skipped the build task and explained back instead.
**Explained back:** Mostly. The owner described a GameObject as the object in the scene, components as its behavior, and scripts as components. The owner named Transform as a default component. The owner said Sprite Renderer is also a default. I corrected that: Sprite Renderer is for 2D images, and an empty GameObject has only Transform. The owner said the player has no third default component. I didn't check that in SampleScene.
**Still unclear:** Which default components an object gets depending on its type (Sprite Renderer for 2D, Mesh Renderer and Box Collider for a 3D Cube).
**Revisit:** Default components by object type. The owner should explain it back once they've checked the Inspector on a Cube.
**Next step:** None. Lesson 1 is complete.

---

### Lesson 2: How scripts run every frame (Update)
**Date:** 2026-12-26
**Computer:** ORONIUSLAPTOP
**Status:** Complete.
**Covered:** A frame is one pass through the game loop. Unity calls `Update` once per frame on each enabled script. Movement per frame is speed times `Time.deltaTime`, the length of the last frame in seconds. That keeps the distance per second the same at any frame rate: a slower computer moves more per frame over fewer frames, and a faster one moves less per frame over more frames.
**Built:** Nothing in code. The owner worked the numbers by hand: 3 units per second at 30 fps (0.1 per frame) and at 120 fps (0.025 per frame).
**Explained back:** Mostly. The owner explained the frame-count and distance-per-frame trade-off. Owner needed hints for `Time.deltaTime` and for the per-frame formula (speed times deltaTime), and answered "I don't know" several times before getting each step.
**Still unclear:** Writing the per-frame formula in code. Not yet tested in a script.
**Revisit:** Speed times `Time.deltaTime` as a per-frame step. Explain it back without hints once the movement script exists.
**Next step:** Owner writes the movement line in their own script when the walking code is started.

---

### Lesson 3: Input Actions (New Input System)
**Date:** 2026-12-26
**Computer:** ORONIUSLAPTOP
**Status:** Complete.
**Covered:** An action is a name for something the player does (Move, Attack). Bindings are the physical controls that trigger an action (W, a gamepad stick, a mouse button). The script asks for the action, not the key, so adding gamepad support later only means adding bindings. The project is already set up for the New Input System.
**Built:** Nothing in code. The Input Actions asset isn't created yet.
**Explained back:** Mostly. The owner said the binding assignment changes, not the script, and that the input system knows the key, so the script doesn't need to. The owner needed a remote analogy and a hint for the "Attack" question.
**Still unclear:** Creating an Input Actions asset in Unity. Not done yet.
**Revisit:** Actions vs bindings. Explain back without hints once the walking script uses an action.
**Next step:** Owner creates an Input Actions asset with a Move action when starting the walking code.

---

### Lesson 4: Reading input every frame
**Date:** 2026-12-26
**Computer:** ORONIUSLAPTOP
**Status:** Concept complete. Setup done, code in progress.
**Covered:** A script reads an action's current value every frame, turns it into a direction, and moves the character by direction × speed × `Time.deltaTime`. Action Type: a Button gives one on/off value, and a Value gives an amount that changes while held. Control Type: Vector2 holds two numbers (x for left/right, y for forward/back). Movement happens on a flat plane, so two numbers are enough; up/down is gravity's job. Holding W and D gives one Vector2 of (1, 1). One Button can't hold that, because each Button gives one on/off answer.
**Built:** Input Actions asset `PlayerInput` with a Player map and a Move action (Value, Vector 2). Move has a 2D Vector composite bound to W, A, S, D. A Player GameObject with CharacterController and PlayerInput (Actions set to the asset, Default Map Player, Behavior left at Send Messages). `PlayerMovement.cs` is attached to Player. Code so far: `Start` gets `playerInput` and `move = playerInput.actions.FindAction("Move")`. `Update` reads `Vector2 moveVector = move.ReadValue<Vector2>()` and builds `Vector3 movementDirection = new Vector3(moveVector.x, 0, moveVector.y)`. The owner chose to read the action in `Update`.
**Where we left off:** The setup is done and the direction is built. Remaining steps, in order: (1) move the "read current move value" comment back above the `moveVector` line; (2) add a speed variable and multiply the direction by it; (3) multiply by `Time.deltaTime`; (4) move the character with the CharacterController; (5) decide how to handle diagonals (W+D gives (1, 1), which is longer than (1, 0)); (6) test in Play mode. Nothing is committed yet.
**Explained back:** Partly. The owner reasoned that the game moves on a plane, not in space, and got Vector2 with one hint. The owner got (1, 1) for W+D after several hints. The owner explained that one Button holds one value, but only after several hints. The Action Type choice (Value) took many hints, and the owner needed a light-switch and steering-wheel analogy.
**Still unclear:** Why Value is the Action Type, in the owner's own words without hints. Why diagonal walking might be faster (vector length) once the speed step is reached. Naming style: camelCase for variables (`moveVector`, not `MoveVector`).
**Revisit:** Button vs Value (Lesson 4). Explain it back without hints once the Move action exists. Vector2 for a 3D game (the plane idea).
**Next step:** Owner continues `PlayerMovement.cs` from "Where we left off" above, one step at a time, in Visual Studio. Tutor reviews each step and asks guiding questions; no code is given unless the owner is stuck after hints.
