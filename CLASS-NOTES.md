# Class notes: ProjectMental2030

This is the running log of lessons. Read it at the start of every session, and add an entry after every lesson. It's the record of what has been learned and what needs revisiting.

**Current milestone:** First-person character controller (walk, sprint, attack placeholder, mouse look, collision).

## Open decisions

- [ ] Input system: Unity's new Input System (recommended, handles keyboard, mouse, and gamepad) or the legacy Input Manager. Owner to decide.
- [x] Unity version: 6000.3.5f2 (from `ProjectSettings/ProjectVersion.txt`). Installed on ORONIUSLAPTOP.
- [ ] Unity's External Script Editor set to Visual Studio 2026? Owner to check in Edit > Preferences > External Tools.
- [ ] Uncommitted work in the repo (`Assets/Scripts/PlayerCam.cs`, `SampleScene.unity`, `.idea/`, `ProjectSettings/SceneTemplateSettings.json`). At session 1, `git status` was clean, and these files are already tracked and committed. Owner to check GitHub Desktop's Changes tab and update this item.

## Revisit list

Concepts the owner should review again before moving on. Remove an item once the owner explains it back correctly.

- Merge conflicts vs automatic merges (Lesson 0). Owner needed a worked example. Explain back without a hint before removing.
- Default components by object type: Transform on every object, Sprite Renderer for 2D, Mesh Renderer and Box Collider for a 3D Cube (Lesson 1).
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
